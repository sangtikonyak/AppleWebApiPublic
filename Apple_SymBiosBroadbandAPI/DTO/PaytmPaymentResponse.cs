namespace SymBiosBroadbandAPI2.DTO
{
    public class PaytmPaymentResponse
    {

        public string Status { get; set; } = string.Empty;

        public string TrasactionDate { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public Double Amount { get; set; }

        public string TransactionId { get; set; } = string.Empty;

        public string PaymentMode { get; set; } = string.Empty;

        public bool isAccountReactivated { get; set; }

        public double? OutstandingAmount { get; set; }

    }
}
