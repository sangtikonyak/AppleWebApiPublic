namespace SymBiosBroadbandAPI2.DTO
{
    public class UserDetailsDTO
    {
        public string? UserId { get; set; }
        public double? Totaloutstanding { get; set; }   
        
        public DateTime? Billdate {  get; set; } 

        public DateTime? Lastdateofpayment { get; set; }
        public string? Packagename { get; set; }
        
        public string? BillNumber { get; set; } 
        public double? MRATE { get; set; } 

        public string? BILLPDF { get;set; }   
        public string? EmailID { get;set; }   
        public string? MobileNumber { get;set; }   
        public string? Name { get;set; }   
        public string? BillAmount { get;set; }   

        public string? Status { get; set; }
         
    }
}
