using System;
using Newtonsoft.Json;

namespace squad_dotnet.ViewModels
{
    public class Customer
    {
        [JsonProperty("id")] public int Id { get; set; }

        [JsonProperty("name")] public string Name { get; set; }

        [JsonProperty("phone_number")] public string PhoneNumber { get; set; }

        [JsonProperty("email")] public string Email { get; set; }

        [JsonProperty("created_at")] public DateTime CreatedAt { get; set; }
    }
}