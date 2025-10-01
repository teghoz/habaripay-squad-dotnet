using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class ErrorResponse
    {
        [JsonProperty("error")] public string Error { get; set; }

        [JsonProperty("error_description")] public string ErrorDescription { get; set; }
    }
}