using Newtonsoft.Json;
using RestSharp;
using Serilog;
using SymBiosBroadbandAPI2.DTO;
using System.Net;
using System.Net.Mail;
using static Google.Apis.Requests.BatchRequest;


namespace SymBiosBroadbandAPI2.Utility
{
    public class MessagingUtility
    {

        private readonly SettingsReader _settingsReader;

        public MessagingUtility(SettingsReader settingsReader)
        {
            _settingsReader = settingsReader;
        }
        public async Task<bool> SendPrimaryEmail(string emails, string body, string subject)
        {
            string response = string.Empty;
            try
            {
                string senderUsernameCld = _settingsReader.GetSenderUsernameMailCLD();
                string senderPasswordCld = _settingsReader.GetSenderPasswordMailCLD();
                string senderEmailCld = _settingsReader.GetSenderMailIdCLD();
                string mailHost = _settingsReader.GetSenderMailCLDHost();

                ServicePointManager.SecurityProtocol =SecurityProtocolType.Tls |SecurityProtocolType.Tls11 |  SecurityProtocolType.Tls12;

                var loginInfo = new NetworkCredential(senderUsernameCld, senderPasswordCld);

                var mailMessage = new MailMessage(senderEmailCld, emails)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                    Priority = MailPriority.High, 
                };
                mailMessage.ReplyToList.Add(new MailAddress(senderEmailCld));

                try
                {
                    using (var client = new SmtpClient(mailHost))
                    {
                        client.Credentials = loginInfo;
                        client.EnableSsl = true;
                        client.Port = 587;

                        await client.SendMailAsync(mailMessage);
                        return true;
                    }
                }
                catch (SmtpFailedRecipientsException ex)
                {
                // Handle failed recipients
                    mailMessage.Headers.Add("X-SES-CONFIGURATION-SET", "Bounced_email");
                    return false;
                }
            }
         
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> SendWhatsappNotification(string url,WhastappRequestBody requestBody)
        {
            try
            {
                Log.Information("whatsapp url " + url);
                var options = new RestClientOptions(url);
                var client = new RestClient(options);
                var request = new RestRequest("");

                string apikey = _settingsReader.GetWatiApiKey();

                request.AddHeader("Authorization", apikey);

                var jsonBody = JsonConvert.SerializeObject(requestBody);

                request.AddJsonBody(jsonBody,false);

                var response = await client.PostAsync(request);

                Log.Information("whatsapp res" + JsonConvert.SerializeObject(response));
                return true;
            }
            catch (Exception e)
            {
                Log.Information("whatsapp sending Failed " + e.ToString());
                return false;
            }
        }

        public async Task<bool>SendSMS(string message,string mobile)
        {
            try
            {
                string url = _settingsReader.Get24SMSBaseUrl() + "&message=" + message + "&mobiles=" + mobile;

                Log.Information("url sms : ", url);

                var options = new RestClientOptions(url);
                var client = new RestClient(options);
                var request = new RestRequest("");

                request.AddHeader("Content-Type", "application/JSON");

                var response = await client.PostAsync(request);

                Log.Information("SMS Response : ", response !=null ? JsonConvert.SerializeObject(response) : "No resposne");
                Log.Information("Mobile no : " + mobile);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Log.Information("SMS SUCCESS : ", response != null ? JsonConvert.SerializeObject(response) : "No resposne");
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception e)
            {
                Log.Information("SMS Sending Failed : ", e.ToString());
                return false;
            }
        }
    }
}
