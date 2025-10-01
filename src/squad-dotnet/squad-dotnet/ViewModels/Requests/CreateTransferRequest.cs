using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Requests
{
    public class CreateTransferRequest
    {
        [JsonProperty("amount")] public decimal Amount { get; set; }

        [JsonProperty("bank_code")] public string BankCode { get; set; }

        [JsonProperty("account_number")] public string AccountNumber { get; set; }

        [JsonProperty("currency")] public string Currency { get; set; } = "NGN";

        [JsonProperty("reference")] public string Reference { get; set; }

        [JsonProperty("narration")] public string Narration { get; set; }

        [JsonProperty("pass_charge")] public bool PassCharge { get; set; }
    }
}