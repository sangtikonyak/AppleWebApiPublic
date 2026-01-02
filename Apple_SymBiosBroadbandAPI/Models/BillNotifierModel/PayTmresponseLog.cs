using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class PayTmresponseLog
    {
        public int Id { get; set; }
        public string ResponseLog { get; set; } = null!;
        public DateTime Createdon { get; set; }
    }
}
