namespace SymBiosBroadbandAPI2.DTO
{
    public class BillPaymentRecieptDTO
    {

        public bool isAutoActivated { get; set; }

        public bool isRecieptAdded { get; set; } 

        public string? message { get; set; }

        public string? userId { get; set; } = string.Empty;
    }
}
