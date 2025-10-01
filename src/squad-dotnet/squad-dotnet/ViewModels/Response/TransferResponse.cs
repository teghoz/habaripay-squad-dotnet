using System;
using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class TransferResponse
    {
        [JsonProperty("id")] public string Id { get; set; }

        [JsonProperty("account_number")] public string AccountNumber { get; set; }

        [JsonProperty("bank_code")] public string BankCode { get; set; }

        [JsonProperty("bank_name")] public string BankName { get; set; }

        [JsonProperty("full_name")] public string FullName { get; set; }

        [JsonProperty("currency")] public string Currency { get; set; }

        [JsonProperty("amount")] public decimal Amount { get; set; }

        [JsonProperty("fee")] public decimal Fee { get; set; }

        [JsonProperty("status")] public string Status { get; set; }

        [JsonProperty("reference")] public string Reference { get; set; }

        [JsonProperty("narration")] public string Narration { get; set; }

        [JsonProperty("requires_approval")] public int RequiresApproval { get; set; }

        [JsonProperty("is_approved")] public int IsApproved { get; set; }

        [JsonProperty("created_at")] public DateTime CreatedAt { get; set; }
    }
}