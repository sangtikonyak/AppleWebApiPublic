using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR
{
    public partial class AddonMaster
    {
        public int AddOnId { get; set; }
        public string AddonServiceName { get; set; } = null!;
        public decimal Mrate { get; set; }
        public decimal Yrate { get; set; }
        public string ApplicablePlans { get; set; } = null!;
        public bool IsActive { get; set; }
        public string LocationApplicable { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Remarks { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
