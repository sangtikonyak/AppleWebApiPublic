using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Onlineqrpaymentclientdetails1
    {
        public byte Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string Username { get; set; } = null!;
        public double Amount { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailId { get; set; } = null!;
        public long PhoneNumber { get; set; }
        public string SubmittedTimestamp { get; set; } = null!;
        public string PaymentStatus { get; set; } = null!;
        public string UpdatedTimeStamp { get; set; } = null!;
        public string Paymentdate { get; set; } = null!;
        public string QrtransactionId { get; set; } = null!;
        public string HashGenerated { get; set; } = null!;
        public long? Whatsappnumber { get; set; }
        public string Qrorderid { get; set; } = null!;
        public string Qrdata { get; set; } = null!;
        public string Paymode { get; set; } = null!;
        public string Responsemsg { get; set; } = null!;
        public byte Responsecode { get; set; }
    }
}
