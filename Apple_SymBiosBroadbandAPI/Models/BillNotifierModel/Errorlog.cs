using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Errorlog
    {
        public decimal Logid { get; set; }
        public string? Errordetails { get; set; }
        public DateTime? Modon { get; set; }
    }
}
