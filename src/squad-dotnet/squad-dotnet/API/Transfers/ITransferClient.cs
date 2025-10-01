using System.Collections.Generic;
using System.Threading.Tasks;
using squad_dotnet.ViewModels;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.Transfers
{
    public interface ITransferClient
    {
        Task<ApiResponse<TransferResponse>> Create(CreateTransferRequest request);
        Task<ApiResponse<TransferResponse>> Get(string transferId);
        Task<ApiResponse<List<TransferResponse>>> GetAll(PaginationRequest pagination = null);
        Task<ApiResponse<List<Bank>>> GetBanks();
        Task<ApiResponse<AccountVerificationResponse>> VerifyAccount(VerifyAccountRequest request);
    }
}