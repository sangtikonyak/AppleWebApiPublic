using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class PayU
    {
        public string? TransactionId { get; set; }
        public string? Date { get; set; }
        public string? PayUId { get; set; }
        public string? Amount { get; set; }
        public string? Status { get; set; }
        public string? CustomerName { get; set; }
        public string? BankName { get; set; }
        public string? Udf1 { get; set; }
    }
}
