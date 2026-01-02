using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Invalidemail
    {
        public int Id { get; set; }
        public string? Userid { get; set; }
        public string? Name { get; set; }
        public string? EmailId { get; set; }
        /// <summary>
        /// P=pending, D=delivered, F=delivery failed
        /// </summary>
        public string? MailDeliveryStatus { get; set; }
        public string? LocationCode { get; set; }
        public string? BillingMonth { get; set; }
        public int? Billcycleid { get; set; }
        public string? BillNumber { get; set; }
        public DateTime? CreatedTimestamp { get; set; }
        public DateTime? DeliveryTimestamp { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime? Billstartdate { get; set; }
        public DateTime? Billenddate { get; set; }
        public string? Username { get; set; }
        public double? Totaloutstanding { get; set; }
        public string? Mobilenumber { get; set; }
        public string? Remarks { get; set; }
    }
}
