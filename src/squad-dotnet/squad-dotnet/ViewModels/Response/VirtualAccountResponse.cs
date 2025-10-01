using System;
using Newtonsoft.Json;

namespace squad_dotnet.ViewModels.Response
{
    public class VirtualAccountResponse
    {
        [JsonProperty("id")] public string Id { get; set; }

        [JsonProperty("account_number")] public string AccountNumber { get; set; }

        [JsonProperty("bank_name")] public string BankName { get; set; }

        [JsonProperty("bank_code")] public string BankCode { get; set; }

        [JsonProperty("business_name")] public string BusinessName { get; set; }

        [JsonProperty("customer_name")] public string CustomerName { get; set; }

        [JsonProperty("customer_email")] public string CustomerEmail { get; set; }

        [JsonProperty("account_type")] public string AccountType { get; set; }

        [JsonProperty("persistent")] public bool Persistent { get; set; }

        [JsonProperty("currency")] public string Currency { get; set; }

        [JsonProperty("status")] public string Status { get; set; }

        [JsonProperty("created_at")] public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")] public DateTime UpdatedAt { get; set; }
    }
}