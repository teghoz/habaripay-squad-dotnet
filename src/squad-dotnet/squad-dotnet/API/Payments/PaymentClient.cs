using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Transactions;
using Newtonsoft.Json;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.Payments
{
    public class PaymentClient : BaseClient, IPaymentClient
    {
        public PaymentClient(HttpClient httpClient, JsonSerializerSettings jsonOptions)
            : base(httpClient, jsonOptions)
        {
        }

        public async Task<ApiResponse<PaymentResponse>> Initiate(InitiatePaymentRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            return await PostAsync<ApiResponse<PaymentResponse>>("transaction/initiate", request);
        }

        public async Task<ApiResponse<Transaction>> Verify(string transactionRef)
        {
            if (string.IsNullOrWhiteSpace(transactionRef))
                throw new ArgumentNullException(nameof(transactionRef));

            return await GetAsync<ApiResponse<Transaction>>($"transaction/verify/{transactionRef}");
        }

        public async Task<ApiResponse<List<Transaction>>> GetTransactions(PaginationRequest pagination = null)
        {
            var url = "transaction";
            if (pagination != null) url += $"?page={pagination.Page}&limit={pagination.Limit}";
            return await GetAsync<ApiResponse<List<Transaction>>>(url);
        }

        public async Task<ApiResponse<Transaction>> GetTransaction(string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                throw new ArgumentNullException(nameof(transactionId));

            return await GetAsync<ApiResponse<Transaction>>($"transaction/{transactionId}");
        }
    }
}