using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Requests
{
    public class UpdateVirtualAccountRequest
    {
        [JsonProperty("business_name")] public string BusinessName { get; set; }

        [JsonProperty("customer_name")] public string CustomerName { get; set; }

        [JsonProperty("status")] public string Status { get; set; }
    }
}