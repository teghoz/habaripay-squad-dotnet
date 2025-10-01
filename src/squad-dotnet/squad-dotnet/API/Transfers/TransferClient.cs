using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using squad_dotnet.ViewModels;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.Transfers
{
    public class TransferClient : BaseClient, ITransferClient
    {
        public TransferClient(HttpClient httpClient, JsonSerializerSettings jsonOptions)
            : base(httpClient, jsonOptions)
        {
        }

        public async Task<ApiResponse<TransferResponse>> Create(CreateTransferRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            return await PostAsync<ApiResponse<TransferResponse>>("payout/transfer", request);
        }

        public async Task<ApiResponse<TransferResponse>> Get(string transferId)
        {
            if (string.IsNullOrWhiteSpace(transferId))
                throw new ArgumentNullException(nameof(transferId));

            return await GetAsync<ApiResponse<TransferResponse>>($"payout/transfer/{transferId}");
        }

        public async Task<ApiResponse<List<TransferResponse>>> GetAll(PaginationRequest pagination = null)
        {
            var url = "payout/transfers";
            if (pagination != null) url += $"?page={pagination.Page}&limit={pagination.Limit}";
            return await GetAsync<ApiResponse<List<TransferResponse>>>(url);
        }

        public async Task<ApiResponse<List<Bank>>> GetBanks()
        {
            return await GetAsync<ApiResponse<List<Bank>>>("payout/banks");
        }

        public async Task<ApiResponse<AccountVerificationResponse>> VerifyAccount(VerifyAccountRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            return await PostAsync<ApiResponse<AccountVerificationResponse>>("payout/account/verify", request);
        }
    }
}