using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR
{
    public partial class Receiptdetail
    {
        public string Userid { get; set; } = null!;
        public string? Receiptid { get; set; }
        public string Receiptnumber { get; set; } = null!;
        public double? Amount { get; set; }
        public string? Instrument { get; set; }
        public string? Chequenoandbank { get; set; }
        public string? Exdtpayment { get; set; }
        public string? Remarks { get; set; }
        public DateTime? Paymentdate { get; set; }
        public decimal? Billcycleid { get; set; }
        public string? Collectionempid { get; set; }
        public string? Modby { get; set; }
        public DateTime? Modon { get; set; }
    }
}
