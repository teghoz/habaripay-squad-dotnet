using squad_dotnet.API.Payments;
using squad_dotnet.API.Transfers;
using squad_dotnet.API.VirtualAccounts;

namespace squad_dotnet.API
{
    public interface ISquadClient
    {
        IPaymentClient Payment { get; }
        ITransferClient Transfer { get; }
        IVirtualAccountClient VirtualAccounts { get; }
    }
}