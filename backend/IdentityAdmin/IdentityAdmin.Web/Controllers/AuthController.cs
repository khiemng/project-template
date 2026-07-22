using IdentityAdmin.Features.Users.Commands.ActivateAccount;
using IdentityAdmin.Features.Users.Commands.AddWindowsUser;
using IdentityAdmin.Features.Users.Commands.GeneratePassword;
using IdentityAdmin.Features.Users.Commands.ResetPassword;
using IdentityAdmin.Features.Users.Commands.ValidateUser;
using IdentityAdmin.Features.Users.Queries.GetUserById;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.Web.Dtos;
using IdentityAdmin.Web.Models;
using IdentityAdmin.Web.Services;
using Microsoft.AspNetCore.RateLimiting;
using MediatR;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace IdentityAdmin.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IMediator _mediatR;
        private readonly HashSet<string> _allowedReturnPrefixes;
        private readonly IConfiguration _configuration;
        private readonly string _apiScope;
        private readonly IPostLogoutRedirectUriService _redirectService;
        private readonly ILogger<AuthController> _logger;
        private readonly IOpenIddictTokenManager _tokenManager;
        private readonly IOpenIddictAuthorizationManager _authorizationManager;
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public AuthController(
            IMediator mediatR,
            IConfiguration configuration,
            IPostLogoutRedirectUriService redirectService,
            ILogger<AuthController> logger,
            IOpenIddictTokenManager tokenManager,
            IOpenIddictAuthorizationManager authorizationManager,
            IAuthenticationSchemeProvider schemeProvider)
        {
            _mediatR = mediatR;
            _configuration = configuration;
            _apiScope = _configuration[AppStrings.ConfigKeys.ApiScope] ?? string.Empty;
            _redirectService = redirectService;
            _logger = logger;
            _tokenManager = tokenManager;
            _authorizationManager = authorizationManager;
            _schemeProvider = schemeProvider;

            _allowedReturnPrefixes = _configuration
                .GetSection(AppStrings.ConfigKeys.AllowedReturnUrlPrefixes)
                .Get<string[]>()?
                .ToHashSet(StringComparer.OrdinalIgnoreCase)
                ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    AppStrings.ReturnUrlAllowedPrefixes.Authorize,
                    AppStrings.ReturnUrlAllowedPrefixes.AuthChangePassword,
                    AppStrings.ReturnUrlAllowedPrefixes.AccountChangePassword
                };
        }

        #region Authorize

        [HttpGet(AppStrings.Routes.Authorize)]
        public async Task<IActionResult> Authorize()
        {
            var request = GetOidcRequest();

            var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!authResult.Succeeded)
                return ChallengeWithRedirect();

            var userId = authResult.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return ForbidOidc();

            var userReuslt = await _mediatR.Send(new GetUserByIdQuery
            {
                UserId = new Guid(userId)
            });

            if (userReuslt.Data is null)
                return ForbidOidc();

            var principal = BuildClaimsPrincipal(
                new GetUserByIdDto
                {
                    Id = userReuslt.Data.UserId,
                    UserName = userReuslt.Data.UserName,
                    Email = userReuslt.Data.Email,
                    FirstName = userReuslt.Data.FirstName,
                    LastName = userReuslt.Data.LastName,
                    AvatarUrl = userReuslt.Data.AvatarUrl,
                    FullName = userReuslt.Data.FullName,
                    AuthenticationType = userReuslt.Data.AuthenticationType,
                },
                OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
            );
            principal.SetScopes(request.GetScopes());
            principal.SetResources(_apiScope);

            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        #endregion

        #region Token Exchange

        [HttpPost(AppStrings.Routes.Token)]
        public async Task<IActionResult> Exchange()
        {
            var request = GetOidcRequest();

            if (request.IsAuthorizationCodeGrantType() || request.IsRefreshTokenGrantType())
            {
                var info = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
                return info.Succeeded
                    ? SignIn(info.Principal!, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)
                    : ForbidOidc();
            }

            if (request.IsClientCredentialsGrantType())
            {
                var principal = BuildClientPrincipal(request.ClientId ?? string.Empty);
                return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            return UnsupportedGrantType();
        }

        #endregion

        #region UserInfo

        [Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
        [HttpGet(AppStrings.Routes.UserInfo)]
        [HttpPost(AppStrings.Routes.UserInfo)]
        public async Task<IActionResult> UserInfo()
        {
            var principal = (await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)).Principal;
            if (principal is null)
                return InvalidToken();

            var userId = principal.GetClaim(Claims.Subject) ?? string.Empty;

            var userReuslt = await _mediatR.Send(new GetUserByIdQuery
            {
                UserId = new Guid(userId)
            });

            if (userReuslt.Data is null)
                return ForbidOidc();

            return Ok(new
            {
                sub = userReuslt.Data.UserId,
                name = userReuslt.Data.UserName,
                email = userReuslt.Data.Email,
                fullName = userReuslt.Data.FullName,
                authenticationType = userReuslt.Data.AuthenticationType,
                permissions = userReuslt.Data.Permissions
            });
        }

        #endregion

        #region Login

        [HttpGet("~/Auth/Login")]
        //[HttpGet("~/Account/Login")]
        public IActionResult Login([FromQuery(Name = "returnUrl")] string? returnUrl)
        {
            _logger.LogInformation(
                "Entered Login GET endpoint. ReturnUrl: {ReturnUrl}, TraceIdentifier: {TraceIdentifier}",
                returnUrl,
                HttpContext.TraceIdentifier);

            _logger.LogInformation(
                "Login page opened. ReturnUrl: {ReturnUrl}, TraceIdentifier: {TraceIdentifier}",
                returnUrl,
                HttpContext.TraceIdentifier);

            if (string.IsNullOrEmpty(returnUrl) || !IsReturnUrlAllowed(returnUrl))
                return BadRequest(AppStrings.Errors.DirectLoginNotAllowed);

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost(AppStrings.Routes.Login)]
        //[HttpPost(AppStrings.Routes.LoginAlt)]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(string identifier, string password, string returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;

            _logger.LogInformation(
                "Login attempt started. Identifier: {Identifier}, ReturnUrl: {ReturnUrl}",
                identifier,
                returnUrl);

            try
            {
                if (!IsReturnUrlAllowed(returnUrl))
                {
                    ModelState.AddModelError(string.Empty, AppStrings.Errors.InvalidReturnUrl);
                    LogLoginModelStateErrors(identifier, returnUrl);
                    _logger.LogWarning(
                        "Login rejected because returnUrl is invalid. Identifier: {Identifier}, ReturnUrl: {ReturnUrl}",
                        identifier,
                        returnUrl);
                    return View();
                }

                if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError(string.Empty, AppStrings.Errors.InvalidLoginAttempt);
                    LogLoginModelStateErrors(identifier, returnUrl);
                    _logger.LogWarning(
                        "Login rejected because identifier or password is empty. Identifier: {Identifier}",
                        identifier);
                    return View();
                }

                var validateUserResult = await _mediatR.Send(new ValidateUserCommand
                {
                    Password = password,
                    UsernameOrEmail = identifier,
                });

                if (!validateUserResult.Success)
                {
                    var errorMessage = !string.IsNullOrWhiteSpace(validateUserResult.Message)
                        ? validateUserResult.Message
                        : AppStrings.Errors.LoginFailed;

                    ModelState.AddModelError(string.Empty, errorMessage);
                    LogLoginModelStateErrors(identifier, returnUrl);
                    _logger.LogWarning(
                        "Login validation failed. Identifier: {Identifier}, Message: {Message}",
                        identifier,
                        errorMessage);
                    return View();
                }

                _logger.LogInformation(
                    "Login validation succeeded. Identifier: {Identifier}, UserId: {UserId}",
                    identifier,
                    validateUserResult.Data);

                var userResult = await _mediatR.Send(new GetUserByIdQuery
                {
                    UserId = validateUserResult.Data!
                });

                if (userResult.Data == null)
                {
                    ModelState.AddModelError(string.Empty, AppStrings.Errors.LoginFailed);
                    LogLoginModelStateErrors(identifier, returnUrl);
                    _logger.LogWarning(
                        "Login failed because user record was not found after validation. Identifier: {Identifier}, UserId: {UserId}",
                        identifier,
                        validateUserResult.Data);
                    return View();
                }

                var userCookiePrincipalData = new UserCookiePrincipalData
                {
                    UserId = userResult.Data.UserId,
                    Permissions = userResult.Data.Permissions
                };
                var principal = BuildCookiePrincipal(userCookiePrincipalData);
                var authProperties = new AuthenticationProperties { IsPersistent = true, RedirectUri = returnUrl };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                _logger.LogInformation(
                    "Login succeeded. UserId: {UserId}, UserName: {UserName}, ReturnUrl: {ReturnUrl}",
                    userResult.Data.UserId,
                    userResult.Data.UserName,
                    returnUrl);

                return LocalRedirect(returnUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error occurred during login. Identifier: {Identifier}, ReturnUrl: {ReturnUrl}",
                    identifier,
                    returnUrl);
                throw;
            }
        }

        [HttpGet(AppStrings.Routes.LoginWindows)]
        public async Task<IActionResult> LoginWindows(string returnUrl)
        {
            if (!IsReturnUrlAllowed(returnUrl))
                return BadRequest(AppStrings.Errors.InvalidReturnUrlShort);

            // Resolve which windows/negotiation scheme is actually registered.
            var scheme = await GetWindowsAuthSchemeAsync();
            if (scheme == null)
            {
                // No Windows/Negotiate handler registered: avoid throwing InvalidOperationException.
                return StatusCode(StatusCodes.Status501NotImplemented, "Windows/Negotiate authentication is not configured on the server.");
            }

            var result = await HttpContext.AuthenticateAsync(scheme);
            if (!result.Succeeded || result.Principal == null)
                return Challenge(scheme);

            var fullName = result.Principal.Identity?.Name;
            if (string.IsNullOrEmpty(fullName))
                return Forbid();

            var parts = fullName.Split('\\');
            var userName = parts.Length == 2 ? parts[1] : fullName;

            var addWindowsUserResult = await _mediatR.Send(new AddWindowsUserCommand { UserName = userName });
            if (!addWindowsUserResult.Success || addWindowsUserResult.Data == null)
                return Forbid();

            var userResult = await _mediatR.Send(new GetUserByIdQuery
            {
                UserId = Guid.Parse(addWindowsUserResult.Data)
            });

            if (userResult.Data == null)
                return Forbid();

            var userCookiePrincipalData = new UserCookiePrincipalData
            {
                UserId = userResult.Data.UserId,
                Permissions = userResult.Data.Permissions
            };
            var principal = BuildCookiePrincipal(userCookiePrincipalData);
            var authProperties = new AuthenticationProperties { IsPersistent = true, RedirectUri = returnUrl };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            return LocalRedirect(returnUrl);
        }

        #endregion

        #region Password Reset

        [HttpGet(AppStrings.Routes.RequestResetPassword)]
        public IActionResult RequestResetPassword()
        {
            _logger.LogInformation(
                "Password reset request page opened. TraceIdentifier: {TraceIdentifier}",
                HttpContext.TraceIdentifier);

            return View(new ResetPasswordViewModel());
        }

        [HttpPost(AppStrings.Routes.RequestResetPassword)]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("password-reset")]
        public async Task<IActionResult> RequestResetPassword(ResetPasswordViewModel model)
        {
            _logger.LogInformation(
                "Password reset request submitted. Email: {Email}, TraceIdentifier: {TraceIdentifier}",
                model.Email,
                HttpContext.TraceIdentifier);

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(string.Empty, AppStrings.Errors.PleaseEnterEmailOrUsername);

                _logger.LogWarning(
                    "Password reset request rejected because email is empty. TraceIdentifier: {TraceIdentifier}",
                    HttpContext.TraceIdentifier);

                return View(model);
            }

            await _mediatR.Send(new GeneratePasswordCommand { EmailOrUsername = model.Email! });

            TempData["Success"] = AppStrings.Success.ResetLinkSent;

            _logger.LogInformation(
                "Password reset link request completed. Email: {Email}, TraceIdentifier: {TraceIdentifier}",
                model.Email,
                HttpContext.TraceIdentifier);

            return RedirectToAction("RequestResetPassword");
        }

        [HttpGet(AppStrings.Routes.ResetPassword)]
        public IActionResult ResetPassword(string email, string token)
        {
            _logger.LogInformation(
                "Password reset link opened. Email: {Email}, TokenLength: {TokenLength}, TraceIdentifier: {TraceIdentifier}",
                email,
                token?.Length ?? 0,
                HttpContext.TraceIdentifier);

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                _logger.LogWarning(
                    "Password reset link rejected because email or token is missing. Email: {Email}, TokenLength: {TokenLength}, TraceIdentifier: {TraceIdentifier}",
                    email,
                    token?.Length ?? 0,
                    HttpContext.TraceIdentifier);

                return BadRequest(AppStrings.Errors.InvalidTokenOrEmail);
            }

            return View(new ResetPasswordViewModel { Token = token, Email = email });
        }

        [HttpPost(AppStrings.Routes.ResetPassword)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            _logger.LogInformation(
                "Password reset submitted. Email: {Email}, TokenLength: {TokenLength}, NewPasswordLength: {NewPasswordLength}, ConfirmPasswordLength: {ConfirmPasswordLength}, TraceIdentifier: {TraceIdentifier}",
                model.Email,
                model.Token?.Length ?? 0,
                model.NewPassword?.Length ?? 0,
                model.ConfirmPassword?.Length ?? 0,
                HttpContext.TraceIdentifier);

            if (!ModelState.IsValid || string.IsNullOrEmpty(model.Token) || string.IsNullOrEmpty(model.Email))
            {
                _logger.LogWarning(
                    "Password reset rejected because model state is invalid or token/email is missing. Email: {Email}, TokenLength: {TokenLength}, TraceIdentifier: {TraceIdentifier}",
                    model.Email,
                    model.Token?.Length ?? 0,
                    HttpContext.TraceIdentifier);

                return View(model);
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, AppStrings.Errors.PasswordsDoNotMatch);

                _logger.LogWarning(
                    "Password reset rejected because passwords do not match. Email: {Email}, TraceIdentifier: {TraceIdentifier}",
                    model.Email,
                    HttpContext.TraceIdentifier);

                return View(model);
            }

            var resetPasswordResult = await _mediatR.Send(new ResetPasswordCommand
            {
                EmailOrUsername = model.Email,
                NewPassword = model.NewPassword!,
                Token = model.Token
            });

            if (resetPasswordResult.Succeeded)
            {
                TempData["Success"] = AppStrings.Success.PasswordResetSuccess;
                var shellAppUrl = _configuration[AppStrings.ConfigKeys.ShellApp];

                _logger.LogInformation(
                    "Password reset succeeded. Email: {Email}, RedirectUrl: {RedirectUrl}, TraceIdentifier: {TraceIdentifier}",
                    model.Email,
                    shellAppUrl,
                    HttpContext.TraceIdentifier);

                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return Redirect(shellAppUrl ?? "/");
            }

            var errors = string.Join("; ", resetPasswordResult.Errors.Select(error => error.Description));

            _logger.LogWarning(
                "Password reset failed. Email: {Email}, Errors: {Errors}, TraceIdentifier: {TraceIdentifier}",
                model.Email,
                errors,
                HttpContext.TraceIdentifier);

            ModelState.AddModelError(string.Empty, AppStrings.Errors.ResetFailed);
            return View(model);
        }

        [HttpGet(AppStrings.Routes.ActivateAccount)]
        public async Task<IActionResult> ActivateAccount(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                ModelState.AddModelError(string.Empty, AppStrings.Errors.UserIdAndTokenRequired);
                return View();
            }

            var activateAccountResult = await _mediatR.Send(new ActivatedAccountCommand
            {
                Token = token,
                UserId = userId
            });

            if (activateAccountResult.Succeeded)
            {
                TempData["Success"] = AppStrings.Success.AccountActivated;
                return RedirectToAction("Login", new { returnUrl = AppStrings.ReturnUrlAllowedPrefixes.Authorize });
            }

            ModelState.AddModelError(string.Empty, AppStrings.Errors.ActivationFailed);
            return View();
        }

        #endregion

        #region SignOut

        [HttpGet(AppStrings.Routes.SignOut)]
        public async Task<IActionResult> SignOut(
            [FromQuery] string? client_id,
            [FromQuery] string? id_token_hint)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Revoke all OpenIddict tokens for the user BEFORE clearing the cookie,
            //    while the subject claim is still accessible from the current principal.
            if (!string.IsNullOrWhiteSpace(userId))
            {
                await RevokeUserTokensAsync(userId);
            }

            // 2. Sign out of the cookie session
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. Resolve the post-logout redirect URI from the trusted DB record.
            //    The client-supplied post_logout_redirect_uri is used only for matching,
            //    never used as the raw redirect target � prevents open redirect attacks.
            var redirectUri = await _redirectService.GetValidRedirectUriAsync(client_id ?? string.Empty);

            _logger.LogInformation(
                "User {UserId} signed out. ClientId: {ClientId}. Redirecting to: {RedirectUri}",
                userId ?? "anonymous", client_id ?? "none", redirectUri);

            if (string.IsNullOrWhiteSpace(redirectUri) || redirectUri == "/")
                return LocalRedirect("/");

            return Redirect(redirectUri);
        }

        /// <summary>
        /// Revokes all active tokens and authorizations for the given subject (userId).
        /// Uses OpenIddict managers directly � safe to call from any endpoint.
        /// </summary>
        private async Task RevokeUserTokensAsync(string subject)
        {
            try
            {
                // Revoke all tokens belonging to this subject
                await foreach (var token in _tokenManager.FindBySubjectAsync(subject))
                {
                    await _tokenManager.TryRevokeAsync(token);
                }

                // Revoke all authorizations belonging to this subject
                await foreach (var authorization in _authorizationManager.FindBySubjectAsync(subject))
                {
                    await _authorizationManager.TryRevokeAsync(authorization);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to revoke OpenIddict tokens/authorizations for user {UserId} during sign-out.", subject);
            }
        }

        #endregion

        #region Helpers

        private bool IsReturnUrlAllowed(string? returnUrl)
        {
            if (string.IsNullOrEmpty(returnUrl))
                return false;

            var decoded = Uri.UnescapeDataString(returnUrl);

            return _allowedReturnPrefixes.Any(prefix =>
                decoded.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                || returnUrl.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        private OpenIddictRequest GetOidcRequest() =>
            HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("OpenID Connect request cannot be retrieved.");

        private IActionResult ChallengeWithRedirect()
        {
            var props = new AuthenticationProperties
            {
                RedirectUri = Request.PathBase + Request.Path +
                              QueryString.Create(Request.Query.Select(p =>
                                  new KeyValuePair<string, string?>(p.Key, p.Value)))
            };

            return Challenge(props, new[] { CookieAuthenticationDefaults.AuthenticationScheme });
        }

        private IActionResult ForbidOidc() =>
            Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

        private IActionResult UnsupportedGrantType() =>
            BadRequest(new
            {
                error = AppStrings.Errors.UnsupportedGrantType,
                error_description = AppStrings.Errors.UnsupportedGrantTypeDescription
            });

        private IActionResult InvalidToken()
        {
            var props = new AuthenticationProperties(new Dictionary<string, string?>
            {
                [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidToken,
                [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = AppStrings.Errors.InvalidTokenDescription
            });

            return Forbid(props, new[] { OpenIddictServerAspNetCoreDefaults.AuthenticationScheme });
        }

        private ClaimsPrincipal BuildClaimsPrincipal(GetUserByIdDto getUserByIdDto, string scheme)
        {
            var claims = new List<Claim>
            {
                new(Claims.Subject, getUserByIdDto.Id.ToString()),
                new(Claims.Username, getUserByIdDto.UserName ?? string.Empty),
                new(Claims.Email, getUserByIdDto.Email ?? string.Empty),
                new(Claims.Name, getUserByIdDto.FullName ?? string.Empty),
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, scheme));
        }

        private ClaimsPrincipal BuildClientPrincipal(string clientId)
        {
            var identity = new ClaimsIdentity(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(Claims.Subject, clientId));
            identity.AddClaim(new Claim(Claims.ClientId, clientId));

            var principal = new ClaimsPrincipal(identity);
            principal.SetScopes(_apiScope);
            principal.SetResources(_apiScope);
            return principal;
        }

        private ClaimsPrincipal BuildCookiePrincipal(UserCookiePrincipalData userCookiePrincipalData)
        {
            var claims = new List<Claim>
            {
                new(Claims.Subject, userCookiePrincipalData.UserId.ToString()),
                new(ClaimTypes.NameIdentifier, userCookiePrincipalData.UserId.ToString())
            };

            claims.AddRange(userCookiePrincipalData.Permissions.Select(code => new Claim("Permissions", code)));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        }

        /// <summary>
        /// Returns the name of the registered Windows/Negotiate authentication scheme if present.
        /// Checks for the standard Negotiate scheme first and falls back to "Windows".
        /// </summary>
        private async Task<string?> GetWindowsAuthSchemeAsync()
        {
            // "Negotiate" is the scheme name from Microsoft.AspNetCore.Authentication.Negotiate
            if (await _schemeProvider.GetSchemeAsync("Negotiate") != null)
                return "Negotiate";

            // Some hosts (IIS/AspNetCoreModule) register a "Windows" scheme instead of "Negotiate".
            if (await _schemeProvider.GetSchemeAsync("Windows") != null)
                return "Windows";

            return null;
        }

        private void LogLoginModelStateErrors(string? identifier, string? returnUrl)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(error => new
                {
                    Field = x.Key,
                    Message = error.ErrorMessage,
                    ExceptionMessage = error.Exception?.Message
                }))
                .ToList();

            if (errors.Count == 0)
                return;

            _logger.LogWarning(
                "Login model state errors. Identifier: {Identifier}, ReturnUrl: {ReturnUrl}, Errors: {@Errors}",
                identifier,
                returnUrl,
                errors);
        }
    }
    #endregion Helpers
}