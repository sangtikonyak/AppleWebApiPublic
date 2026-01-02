using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class Onlinepaymentclientdetails3
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string? Username { get; set; }
        public decimal Amount { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailId { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string BillingAddress { get; set; } = null!;
        public int Pincode { get; set; }
        public DateTime SubmittedTimestamp { get; set; }
        public string? PaymentStatus { get; set; }
        public bool? PaymentStatusChecked { get; set; }
        public DateTime? UpdatedTimeStamp { get; set; }
        public string? TransactionId { get; set; }
        public string? HashGenerated { get; set; }
        public string Qrid { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Qrdata { get; set; } = null!;
        public byte[]? Qrimage { get; set; }
    }
}
