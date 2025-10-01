using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using squad_dotnet.API.Payments;
using squad_dotnet.API.Transfers;
using squad_dotnet.API.VirtualAccounts;
using squad_dotnet.ViewModels.Config;

namespace squad_dotnet.API
{
    public class SquadClient : ISquadClient, IDisposable
    {
        private readonly SquadConfig _config;
        private readonly HttpClient _httpClient;

        public SquadClient(SquadConfig config, HttpClient httpClient = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = httpClient ?? new HttpClient();

            ConfigureHttpClient();

            var jsonOptions = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            // Initialize only the clients that actually exist in Squad API
            Payment = new PaymentClient(_httpClient, jsonOptions);
            Transfer = new TransferClient(_httpClient, jsonOptions);
            VirtualAccounts = new VirtualAccountClient(_httpClient, jsonOptions);
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        public IPaymentClient Payment { get; }
        public ITransferClient Transfer { get; }
        public IVirtualAccountClient VirtualAccounts { get; }

        private void ConfigureHttpClient()
        {
            _httpClient.BaseAddress = new Uri(_config.BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);

            var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(_config.SecretKey + ":"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", authValue);

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
    }
}