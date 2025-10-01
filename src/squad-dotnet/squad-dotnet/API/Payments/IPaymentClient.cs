using System.Collections.Generic;
using System.Threading.Tasks;
using System.Transactions;
using squad_dotnet.ViewModels.Requests;
using squad_dotnet.ViewModels.Response;

namespace squad_dotnet.API.Payments
{
    public interface IPaymentClient
    {
        Task<ApiResponse<PaymentResponse>> Initiate(InitiatePaymentRequest request);
        Task<ApiResponse<Transaction>> Verify(string transactionRef);
        Task<ApiResponse<List<Transaction>>> GetTransactions(PaginationRequest pagination = null);
        Task<ApiResponse<Transaction>> GetTransaction(string transactionId);
    }
}