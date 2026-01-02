namespace SymBiosBroadbandAPI2.DTO
{
    public class BillPaymentDetailsDTO
    {

        public string Username { get; set; } = String.Empty;

        public double OutstandingAmount { get; set; }
        
        public DateTime? BillDate { get; set; }  

        public string BillNumber { get;set; } = string.Empty;

        public string Mobile {  get; set; } = string.Empty;

        public string Email {  get; set; } = string.Empty;  
        public bool enablePayment {  get; set; }  
    }
}
