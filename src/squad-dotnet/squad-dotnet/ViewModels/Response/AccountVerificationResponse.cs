using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class AccountVerificationResponse
    {
        [JsonProperty("account_number")] public string AccountNumber { get; set; }

        [JsonProperty("account_name")] public string AccountName { get; set; }

        [JsonProperty("bank_id")] public int BankId { get; set; }
    }
}