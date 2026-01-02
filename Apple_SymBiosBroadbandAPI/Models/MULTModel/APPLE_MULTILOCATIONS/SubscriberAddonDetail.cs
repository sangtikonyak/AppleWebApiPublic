using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class SubscriberAddonDetail
    {
        public string? UserId { get; set; }
        public int AddOnId { get; set; }
        public string AddonServiceName { get; set; } = null!;
        public string PaymentMode { get; set; } = null!;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedOn { get; set; }

        public virtual AddonMaster AddOn { get; set; } = null!;
    }
}
