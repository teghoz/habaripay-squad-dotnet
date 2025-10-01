using System.Collections.Generic;
using System.Threading.Tasks;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.VirtualAccounts
{
    public interface IVirtualAccountClient
    {
        Task<ApiResponse<VirtualAccountResponse>> CreateAsync(CreateVirtualAccountRequest request);
        Task<ApiResponse<VirtualAccountResponse>> GetAsync(string accountId);
        Task<ApiResponse<List<VirtualAccountResponse>>> GetAllAsync(PaginationRequest pagination = null);
        Task<ApiResponse<VirtualAccountResponse>> UpdateAsync(string accountId, UpdateVirtualAccountRequest request);
    }
}