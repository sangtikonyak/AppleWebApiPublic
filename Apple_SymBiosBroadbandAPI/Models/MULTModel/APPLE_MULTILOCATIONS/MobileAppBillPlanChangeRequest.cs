using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class MobileAppBillPlanChangeRequest
    {
        public int Id { get; set; }
        public string Userid { get; set; } = null!;
        public string Currentbillplan { get; set; } = null!;
        public string Requestedbillplan { get; set; } = null!;
        public DateTime Requestdate { get; set; }
        public DateTime? Modon { get; set; }
        public string Status { get; set; } = null!;
    }
}
