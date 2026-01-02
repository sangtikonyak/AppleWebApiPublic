using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class AddonMaster
    {
        public int AddOnId { get; set; }
        public string AddonServiceName { get; set; } = null!;
        public decimal Mrate { get; set; }
        public decimal Yrate { get; set; }
        public string? ApplicablePlans { get; set; }
        public bool IsActive { get; set; }
        public string LocationApplicable { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string? Remarks { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string? Description { get; set; }
    }
}
