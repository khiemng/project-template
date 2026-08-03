using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace IdentityAdmin.Infrastructure.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly MailerSendSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<MailerSendSettings> options, ILogger<EmailService> logger, HttpClient? httpClient = null)
        {
            var handler = new HttpClientHandler
            {
                UseProxy = false
            };

            _settings = options.Value;
            _logger = logger;
            _httpClient = httpClient ?? new HttpClient(handler);
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            if (!_settings.Enabled)
            {
                _logger.LogInformation("Email sending is disabled. Skipping email to {To} with subject {Subject}.", to, subject);
                return;
            }

            var request = new
            {
                from = new { email = _settings.FromEmail, name = _settings.FromName },
                to = new[] { new { email = to } },
                subject,
                html = body,
                text = "This is a text fallback version of the email."
            };

            var json = JsonSerializer.Serialize(request);
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.mailersend.com/v1/email")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

            using var response = await _httpClient.SendAsync(httpRequest);

            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogInformation(
                "MailerSend response. StatusCode: {StatusCode}. ResponseBody: {ResponseBody}",
                (int)response.StatusCode,
                responseBody);

            _logger.LogInformation(
                "MailerSend config. FromEmail: '{FromEmail}', FromName: '{FromName}'",
                _settings.FromEmail,
                _settings.FromName);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Failed to send email to {To}. StatusCode: {StatusCode}. Response: {ResponseBody}",
                    to,
                    (int)response.StatusCode,
                    responseBody);

                throw new HttpRequestException(
                    $"MailerSend returned HTTP {(int)response.StatusCode}: {responseBody}");
            }
        }
    }
}
