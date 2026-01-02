using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SymBiosBroadbandAPI2.DTO
{
    public class PaytmResponse
    {
        [ValidateNever]
        public string BANKNAME { get; set; }

        [ValidateNever]
        public string BANKTXNID { get; set; }
        public string CHECKSUMHASH { get; set; }
        public string CURRENCY { get; set; }
        public string MID { get; set; }

        [ValidateNever]
        public string GATEWAYNAME { get; set; }
        public string ORDERID { get; set; }

        [ValidateNever]
        public string PAYMENTMODE { get; set; }
        public string RESPCODE { get; set; }
        public string STATUS { get; set; }
        public string RESPMSG { get; set; }
        public string TXNAMOUNT { get; set; }

        [ValidateNever]
        public string TXNDATE { get; set; }

        [ValidateNever]
        public string TXNID { get; set; }
    }
    



}
