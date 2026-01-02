using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class Llservicecallrecord
    {
        public string Issueid { get; set; } = null!;
        public string Userid { get; set; } = null!;
        public DateTime? Issuereporteddatetime { get; set; }
        public DateTime? Issuefixeddatetime { get; set; }
        public DateTime? Issueresolveddatetime { get; set; }
        public string? Issue { get; set; }
        public string? Issuecause { get; set; }
        public string? Issueassignedto { get; set; }
        public string? Raisedby { get; set; }
        public string? Modby { get; set; }
        public string? Closedby { get; set; }
        public string? Status { get; set; }
        public DateTime? Modon { get; set; }
        public string? Callingnumber { get; set; }
    }
}
