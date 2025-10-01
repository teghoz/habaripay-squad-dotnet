using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class PaginationResponse
    {
        [JsonProperty("total")] public int Total { get; set; }

        [JsonProperty("page")] public int Page { get; set; }

        [JsonProperty("limit")] public int Limit { get; set; }

        [JsonProperty("pages")] public int Pages { get; set; }
    }
}