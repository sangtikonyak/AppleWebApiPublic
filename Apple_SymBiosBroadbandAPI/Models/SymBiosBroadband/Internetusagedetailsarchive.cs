using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.SymBiosBroadband
{
    public partial class Internetusagedetailsarchive
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Month { get; set; } = null!;
        public string Year { get; set; } = null!;
        public string? Userid { get; set; }
        public string Totalusage { get; set; } = null!;
        public string Internetusagedetails { get; set; } = null!;
        public string? Updatemode { get; set; }
    }
}
