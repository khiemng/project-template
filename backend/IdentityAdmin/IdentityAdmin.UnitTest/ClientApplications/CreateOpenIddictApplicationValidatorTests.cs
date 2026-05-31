using FluentAssertions;
using IdentityAdmin.Features.ClientApplications.Commands.CreateOpenIddictApplication;

namespace IdentityAdmin.UnitTest.ClientApplications
{
    public class CreateOpenIddictApplicationValidatorTests
    {
        [Fact]
        public void Validate_WithEmptyClientType_ReturnsRequiredError()
        {
            var validator = new CreateOpenIddictApplicationValidator();

            var result = validator.Validate(new CreateOpenIddictApplicationCommand
            {
                ClientId = "alpha-client",
                DisplayName = "Alpha",
                ClientType = string.Empty,
                ConsentType = "explicit",
                Permissions = ["permission"]
            });

            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(error =>
                error.PropertyName == nameof(CreateOpenIddictApplicationCommand.ClientType) &&
                error.ErrorMessage == "Client type is required.");
        }

        [Fact]
        public void Validate_WithEmptyConsentType_ReturnsRequiredError()
        {
            var validator = new CreateOpenIddictApplicationValidator();

            var result = validator.Validate(new CreateOpenIddictApplicationCommand
            {
                ClientId = "alpha-client",
                DisplayName = "Alpha",
                ClientType = "confidential",
                ConsentType = string.Empty,
                Permissions = ["permission"]
            });

            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(error =>
                error.PropertyName == nameof(CreateOpenIddictApplicationCommand.ConsentType) &&
                error.ErrorMessage == "Consent type is required.");
        }
    }
}