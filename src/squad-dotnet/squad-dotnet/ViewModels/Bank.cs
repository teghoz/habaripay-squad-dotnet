using Newtonsoft.Json;

namespace squad_dotnet.ViewModels
{
    public class Bank
    {
        [JsonProperty("id")] public int Id { get; set; }

        [JsonProperty("code")] public string Code { get; set; }

        [JsonProperty("name")] public string Name { get; set; }

        [JsonProperty("type")] public string Type { get; set; }
    }
}