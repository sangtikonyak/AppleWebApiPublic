using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class Pagelevelaccess
    {
        public string PageName { get; set; } = null!;
        public string PageAccessUsernames { get; set; } = null!;
        public string? PageAccessModule { get; set; }
    }
}
