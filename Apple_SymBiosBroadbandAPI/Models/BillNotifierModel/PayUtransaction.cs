using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class PayUtransaction
    {
        public string PayUtransactionId { get; set; } = null!;
        public DateTime TransactionDateTime { get; set; }
        public string? PayUid { get; set; }
        public decimal? Amount { get; set; }
        public string Status { get; set; } = null!;
        public string? CustomerName { get; set; }
        public string? BankName { get; set; }
        public string UserId { get; set; } = null!;
    }
}
