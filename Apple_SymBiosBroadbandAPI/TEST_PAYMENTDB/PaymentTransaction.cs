using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.TEST_PAYMENTDB
{
    public partial class PaymentTransaction
    {
        public int Id { get; set; }
        public string? AccountNumber { get; set; }
        public string? UserName { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? Orderid { get; set; }
        public string? Status { get; set; }
        public double? Amount { get; set; }
        public string? EmailId { get; set; }
        public string? MobileNumber { get; set; }
    }
}
