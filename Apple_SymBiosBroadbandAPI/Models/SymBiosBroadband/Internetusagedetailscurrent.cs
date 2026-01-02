using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.SymBiosBroadband
{
    public partial class Internetusagedetailscurrent
    {
        public string Username { get; set; } = null!;
        public string? Userid { get; set; }
        public DateTime Lastsynced { get; set; }
        public string Totalusage { get; set; } = null!;
        public string Internetusagedetails { get; set; } = null!;
        public string? Updatemode { get; set; }
    }
}
