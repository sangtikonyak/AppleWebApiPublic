namespace SymBiosBroadbandAPI2.DTO
{
    public class PaytmValidateTransactionResponseBody
    {
        public ResponseHead Head { get; set; }
        public ResponseBody Body { get; set; }
    }

    public class ResponseHead
    {
        public string ResponseTimestamp { get; set; }
        public string Version { get; set; }
        public string Signature { get; set; }
    }

    public class ResponseBody
    {
        public ResponseResultInfo ResultInfo { get; set; }
        public string TxnId { get; set; }
        public string OrderId { get; set; }
        public string TxnAmount { get; set; }
        public string TxnType { get; set; }
        public string GatewayName { get; set; }
        public string BankName { get; set; }
        public string Mid { get; set; }
        public string PaymentMode { get; set; }
        public string RefundAmt { get; set; }
        public string TxnDate { get; set; }
    }

    public class ResponseResultInfo
    {
        public string ResultStatus { get; set; }
        public string ResultCode { get; set; }
        public string ResultMsg { get; set; }
    }
}
