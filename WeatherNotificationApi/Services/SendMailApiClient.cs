using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace WeatherNotificationApi.Services
{
    public class SendMailApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SendMailApiClient> _logger;

        public SendMailApiClient(HttpClient httpClient, ILogger<SendMailApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task SendMailAsync(string subject, string content, string receiverMail)
        {
            var mailRequest = new
            {
                sender = "emircn.acar@gmail.com",
                receiver = receiverMail,
                subject = subject,
                content = content
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://localhost:7200/api/mail/send", mailRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException(error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation("Sending Error: {exception} ", ex);
            }
        }
    }
}