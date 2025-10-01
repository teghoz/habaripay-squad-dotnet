using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Requests
{
    public class CreateVirtualAccountRequest
    {
        [JsonProperty("business_name")] public string BusinessName { get; set; }

        [JsonProperty("customer_email")] public string CustomerEmail { get; set; }

        [JsonProperty("customer_name")] public string CustomerName { get; set; }

        [JsonProperty("account_type")] public string AccountType { get; set; } = "collection";

        [JsonProperty("persistent")] public bool Persistent { get; set; } = true;

        [JsonProperty("bank_code")] public string BankCode { get; set; }

        [JsonProperty("currency")] public string Currency { get; set; } = "NGN";

        [JsonProperty("meta_data")] public object MetaData { get; set; }
    }
}