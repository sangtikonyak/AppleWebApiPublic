using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Tmpemailcampaign
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Emailid { get; set; }
        public string? Userid { get; set; }
        public string? Maildeliverystatus { get; set; }
        public DateTime? Deliverytimestamp { get; set; }
        public string? Emailsentfrom { get; set; }
        public string? Isinvalidemail { get; set; }
    }
}
