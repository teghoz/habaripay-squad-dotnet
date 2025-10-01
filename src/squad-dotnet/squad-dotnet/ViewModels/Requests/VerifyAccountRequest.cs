using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Requests
{
    public class VerifyAccountRequest
    {
        [JsonProperty("bank_code")] public string BankCode { get; set; }

        [JsonProperty("account_number")] public string AccountNumber { get; set; }
    }
}