using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using squad_dotnet.Exceptions;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API
{
    public abstract class BaseClient
    {
        protected readonly HttpClient HttpClient;
        protected readonly JsonSerializerSettings JsonOptions;

        protected BaseClient(HttpClient httpClient, JsonSerializerSettings jsonOptions)
        {
            HttpClient = httpClient;
            JsonOptions = jsonOptions;
        }

        protected async Task<T> GetAsync<T>(string url)
        {
            var response = await HttpClient.GetAsync(url);
            return await HandleResponse<T>(response);
        }

        protected async Task<T> PostAsync<T>(string url, object data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.None, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await HttpClient.PostAsync(url, content);
            return await HandleResponse<T>(response);
        }

        protected async Task<T> PutAsync<T>(string url, object data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.None, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await HttpClient.PutAsync(url, content);
            return await HandleResponse<T>(response);
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                try
                {
                    var error = JsonConvert.DeserializeObject<ErrorResponse>(content, JsonOptions);
                    throw new SquadException(
                        $"HTTP {(int)response.StatusCode}: {error?.Error ?? response.ReasonPhrase}",
                        error?.ErrorDescription,
                        (int)response.StatusCode);
                }
                catch (JsonException)
                {
                    throw new SquadException(
                        $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}",
                        content,
                        (int)response.StatusCode);
                }

            try
            {
                return JsonConvert.DeserializeObject<T>(content, JsonOptions);
            }
            catch (JsonException ex)
            {
                throw new SquadException("Failed to deserialize response", ex.Message, 500);
            }
        }
    }
}