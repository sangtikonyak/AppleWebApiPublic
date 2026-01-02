using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class MobileAppVersion
    {
        public int Id { get; set; }
        public string? Platform { get; set; }
        public string? VersionCode { get; set; }
        public string? ReleaseDate { get; set; }
        public string? Priority { get; set; }
        public int? AppCode { get; set; }
    }
}
