namespace SymBiosBroadbandAPI2.DTO
{
    public class PaymentDTO
    {
       public DateTime? PaymentDate { get; set; }

       public double Amount { get; set; }

       public string? ReceiptId { get; set; }

        public string? Instrument { get;set; }
        public string? Specifications { get;set; }

        public DateTime? ModeOn { get;set; }    
    }
}
