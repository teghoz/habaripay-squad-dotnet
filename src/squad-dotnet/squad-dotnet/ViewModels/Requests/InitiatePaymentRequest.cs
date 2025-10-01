using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Requests
{
    public class InitiatePaymentRequest
    {
        [JsonProperty("amount")] public decimal Amount { get; set; }

        [JsonProperty("email")] public string Email { get; set; }

        [JsonProperty("currency")] public string Currency { get; set; } = "NGN";

        [JsonProperty("initiate_type")] public string InitiateType { get; set; } = "inline";

        [JsonProperty("payment_channels")]
        public string[] PaymentChannels { get; set; } = { "card", "bank", "transfer" };

        [JsonProperty("customer_name")] public string CustomerName { get; set; }

        [JsonProperty("metadata")] public object Metadata { get; set; }

        [JsonProperty("pass_charge")] public bool PassCharge { get; set; }

        [JsonProperty("reference")] public string Reference { get; set; }

        [JsonProperty("callback_url")] public string CallbackUrl { get; set; }
    }
}