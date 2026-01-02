using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class PaytmTransactionDetailsMobileApp
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public string Orderid { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal Amount { get; set; }
        public string EmailId { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string Signature { get; set; } = null!;
        public string TxnToken { get; set; } = null!;
        public string? PaymentMode { get; set; }
        public string? BankTxnid { get; set; }
        public string? Remarks { get; set; }
        public decimal? RefundAmount { get; set; }
        public string? ResultCode { get; set; }
        public string? BillMonth { get; set; }
        public string? PaymentGateway { get; set; }
    }
}
