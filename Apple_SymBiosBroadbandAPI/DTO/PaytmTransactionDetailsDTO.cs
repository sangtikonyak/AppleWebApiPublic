namespace SymBiosBroadbandAPI2.DTO
{
    public class PaytmTransactionDetailsDTO
    {

        public string AccountNumber { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public string Orderid { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal Amount { get; set; }
        public string? PaymentMode { get; set; }
        public string? BankTxnid { get; set; }
        public string? RefundMessage { get; set; }
        public decimal? RefundAmount { get; set; }
       
    }
}
