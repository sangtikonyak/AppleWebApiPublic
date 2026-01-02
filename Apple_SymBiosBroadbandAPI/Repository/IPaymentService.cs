using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;

namespace SymBiosBroadbandAPI2.Repository
{
    public interface IPaymentService
    {

        Task<object> GenerateTransactionToken(PaymentTransactionDTO paymentTransactionDTO,string userid,string gateway);

        Task<PaytmValidateTransactionResponseBody> TransactionStatus(string orderId);

        Task<TransactionUpdateResponse> verifyTransactionsDynamicQR(List<string> userId, string branchId,string username,string password);

        Task<PaytmPaymentResponse> UpdatePaytmTransaction(PaytmValidateTransactionResponseBody paytmResponse,string BanktxnId,PaytmResponse paytmResBody,string branchId);

        Task SaveTransactionLocally(PaytmMobileAppLog paytmMobileAppLog);

        Task<BillPaymentDetailsDTO> GetBillPaymentDetails(string userId);

        Task<List<PaytmTransactionDetailsDTO>> GetLast6MonthsTransactions(string userId,string status,bool verify,string branchId);
    }
}
