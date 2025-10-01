using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class PaginationRequest
    {
        [JsonProperty("page")] public int Page { get; set; } = 1;

        [JsonProperty("limit")] public int Limit { get; set; } = 20;
    }
}