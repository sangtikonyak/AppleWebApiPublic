using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class Tempdatatransfer
    {
        public string? Sl { get; set; }
        public string Username { get; set; } = null!;
        public double? Download { get; set; }
        public double? Upload { get; set; }
        public double? Total { get; set; }
    }
}
