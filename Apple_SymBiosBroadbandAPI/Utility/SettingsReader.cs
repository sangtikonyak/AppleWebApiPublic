namespace SymBiosBroadbandAPI2.Utility
{
    public class SettingsReader
    {

        private readonly IConfiguration _configuration;

        public SettingsReader(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetSenderUsernameMailCLD()
        {
            return _configuration.GetSection("EmailCLD:SENDEREMAILUSERNAMECLD").Value.ToString();
        }

        public string GetSenderPasswordMailCLD()
        {
            return _configuration.GetSection("EmailCLD:SENDEREMAILPASSWORDCLD").Value.ToString();
        }

        public string GetSenderMailCLDHost()
        {
            return _configuration.GetSection("EmailCLD:SMTPCLD").Value.ToString();
        }

        public string GetSenderMailIdCLD()
        {
            return _configuration.GetSection("EmailCLD:SENDEREMAILIDCLD").Value.ToString();
        } 
        public string GetWatiBaseUrl()
        {
            return _configuration.GetSection("whatsapp:baseurl").Value.ToString();
        } 
        public string GetWatiApiKey()
        {
            return _configuration.GetSection("whatsapp:apikey").Value.ToString();
        }

        public string Get24OnlineBaseUrl()
        {
            return _configuration.GetSection("24online:baseurl").Value;
        } 
        public string Get24OnlineUsername()
        {
            return _configuration.GetSection("24online:username").Value;
        } 
        public string Get24OnlinePassword()
        {
            return _configuration.GetSection("24online:password").Value;
        }

        public string Get24SMSBaseUrl()
        {
            return _configuration.GetSection("sms:smsbaseurl").Value;
        }

        public string GetPaymentSuccessSMS()
        {

            return _configuration.GetSection("sms:PAYMENT_SUCCESS_MESSAGE_SMS").Value;
        }  
        public string GetPreSRSMS()
        {

            return _configuration.GetSection("sms:SR_PRE_RAISE_SMS").Value;
        }
        public string GetServerSRUploadsPath()
        {

            return _configuration.GetSection("sr:serveruploadpath").Value;
        } 
        public string GetTollfreeNumber()
        {

            return _configuration.GetSection("contact:tollfree").Value;
        }

        public string GetPaymentEnable()
        {
            return _configuration.GetSection("PaytmCredentials:PAYMENT_ENABLE").Value;
        }

        public string GetPaytmTransactionUrl()
        {
            return _configuration.GetSection("PaytmCredentials:INITIATE_TRANSACTION_URL").Value;
        } 
        public string GetPaytmTransactionStatusUrl()
        {
            return _configuration.GetSection("PaytmCredentials:TRANSACTION_STATUS_URL").Value;
        }
    }
}
