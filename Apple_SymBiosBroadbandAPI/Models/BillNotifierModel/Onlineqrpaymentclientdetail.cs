using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Onlineqrpaymentclientdetail
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string? Username { get; set; }
        public decimal Amount { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailId { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? SubmittedTimestamp { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime? UpdatedTimeStamp { get; set; }
        public DateTime? Paymentdate { get; set; }
        public string? QrtransactionId { get; set; }
        public string? HashGenerated { get; set; }
        public string? Whatsappnumber { get; set; }
        public string? Qrorderid { get; set; }
        public string? Qrdata { get; set; }
        public string? Paymode { get; set; }
        public string? Responsemsg { get; set; }
        public string? Responsecode { get; set; }
        public string? PaymentGateway { get; set; }
    }
}
