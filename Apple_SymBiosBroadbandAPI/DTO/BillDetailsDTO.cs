namespace SymBiosBroadbandAPI2.DTO
{
    public class BillDetailsDTO
    {
        public string BillNumber { get; set; } = string.Empty;
        public DateTime? BillDate { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public double TotalOutstanding { get; set; }
        public DateTime? LastDateOfPayment { get; set; }
        public string? FirstBill { get; set; }
        public DateTime? BillEndDate { get; set; }
        
        public bool? IsCancelled { get; set; }

        
    }
}
