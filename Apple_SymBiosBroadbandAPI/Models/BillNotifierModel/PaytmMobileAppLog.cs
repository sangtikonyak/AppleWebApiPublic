using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class PaytmMobileAppLog
    {
        public int Id { get; set; }
        public string? Message { get; set; }
        public string? MessageTemplate { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? Identifier { get; set; }
    }
}
