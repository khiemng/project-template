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

        public EmailService(IOptions<MailerSendSettings> options, HttpClient? httpClient = null)
        {
            var handler = new HttpClientHandler
            {
                UseProxy = false // Disable any system proxy
            };

            _settings = options.Value;
            _httpClient = httpClient ?? new HttpClient(handler);
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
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

            var response = await _httpClient.SendAsync(httpRequest);
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"MailerSend Response: {response.StatusCode} - {responseBody}");
            response.EnsureSuccessStatusCode();
        }
    }
}
