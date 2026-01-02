using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class MailQueue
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
        public bool? IsInvalidEmail { get; set; }
        public string? Billfilename { get; set; }
        public string? Pdfbillfullpath { get; set; }
        public string? Billplanid { get; set; }
        public string? BillFileUrlName { get; set; }
        public string? BillFileUrlNameTemp { get; set; }
        public string? EmailSentFrom { get; set; }
        public string? Remarks { get; set; }
        public bool? Pdfgenerated { get; set; }
        public string? Whatsappnumber { get; set; }
        public double? Totaloutstandingwithlatefine { get; set; }
        public string? Qrid { get; set; }
        public string? Status { get; set; }
        public string? Qrdata { get; set; }
        public string? Qrimage { get; set; }
        public string? Qrname { get; set; }
        public string? Qrpath { get; set; }
        public string? Qrorderid { get; set; }
        public DateTime? Duedate1 { get; set; }
        public DateTime? Duedate2 { get; set; }
        public double? Totaloutstandingwithlatefine2 { get; set; }
    }
}
