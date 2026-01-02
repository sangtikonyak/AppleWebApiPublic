namespace SymBiosBroadbandAPI2.DTO
{
    public class TransactionPaytmResponseBody
    {
        public Head Head { get; set; }

        public Body Body { get; set; }
    }

   public class Head
    {
        public string Signature { get; set; }
        public string Version { get; set; }
    }

   public class Body
    {
        public ResultInfo ResultInfo { get; set; }
        public string TxnToken { get; set; }

        public bool IsPromoCodeValid { get; set; }
    }
    public class ResultInfo
    {
        public string ResultStatus { get; set; }
        public string ResultCode { get; set; }
        public string ResultMsg { get; set; }
    }
}
