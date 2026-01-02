using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class MobileAppBanner
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string Link { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
