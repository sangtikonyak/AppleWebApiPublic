using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;

namespace SymBiosBroadbandAPI2.DTO
{
    public class UserCurrentActiveBillPlan
    {

        public IEnumerable<Billplan>? ActiveBillPlans { get; set; } 

        public string? CurrentActiveOTTAddon { get; set; }  

        public string? CurrentActiveBillPlan { get; set; }
        
        public IEnumerable<AddonMasterDTO> OTTPlans { get; set; } 
    }
}
