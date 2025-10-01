using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.VirtualAccounts
{
    public class VirtualAccountClient : BaseClient, IVirtualAccountClient
    {
        public VirtualAccountClient(HttpClient httpClient, JsonSerializerSettings jsonOptions)
            : base(httpClient, jsonOptions)
        {
        }

        public async Task<ApiResponse<VirtualAccountResponse>> CreateAsync(CreateVirtualAccountRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            return await PostAsync<ApiResponse<VirtualAccountResponse>>("virtual-account", request);
        }

        public async Task<ApiResponse<VirtualAccountResponse>> GetAsync(string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                throw new ArgumentNullException(nameof(accountId));

            return await GetAsync<ApiResponse<VirtualAccountResponse>>($"virtual-account/{accountId}");
        }

        public async Task<ApiResponse<List<VirtualAccountResponse>>> GetAllAsync(PaginationRequest pagination = null)
        {
            var url = "virtual-accounts";
            if (pagination != null) url += $"?page={pagination.Page}&limit={pagination.Limit}";
            return await GetAsync<ApiResponse<List<VirtualAccountResponse>>>(url);
        }

        public async Task<ApiResponse<VirtualAccountResponse>> UpdateAsync(string accountId,
            UpdateVirtualAccountRequest request)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                throw new ArgumentNullException(nameof(accountId));
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            return await PutAsync<ApiResponse<VirtualAccountResponse>>($"virtual-account/{accountId}", request);
        }
    }
}