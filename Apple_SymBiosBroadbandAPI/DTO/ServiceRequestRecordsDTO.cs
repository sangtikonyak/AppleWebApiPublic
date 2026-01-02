using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;

namespace SymBiosBroadbandAPI2.DTO
{
    public class ServiceRequestRecordsDTO
    {

        public List<Servicecallrecord>? Servicecallrecords {  get; set; }   
        
        public bool IsPending { get; set; } 
        public string? Message { get; set; } = string.Empty;


    }
}
