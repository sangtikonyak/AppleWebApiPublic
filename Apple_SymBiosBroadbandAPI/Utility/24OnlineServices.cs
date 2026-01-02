using Newtonsoft.Json;
using RestSharp;
using Serilog;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DTO;
using System;

namespace SymBiosBroadbandAPI2.Utility
{
    public class TwentyFourOnlineService
    {

        private readonly IConfiguration _configuration;

        private readonly SettingsReader _settingsReader;

        public TwentyFourOnlineService(IConfiguration configuration,SettingsReader settingsReader)
        {
            _configuration = configuration;
            _settingsReader = settingsReader;
        }

        public async Task<bool> AccountReactivation(string accountId,string status)
        {
            try
            {

                string baseurl = _settingsReader.Get24OnlineBaseUrl();

                var options = new RestClientOptions(baseurl+ "service/UserService/changeStatus");
                var client = new RestClient(options);
                var request = new RestRequest("");

                var requestBody = new
                {
                    username = new List<string>() { accountId },
                    status = new List<string>() { status }
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);

                request.AddJsonBody(jsonBody);

                var response = await client.PostAsync(request);

                Log.Information("24 Online Reactivation : " + JsonConvert.SerializeObject(response.Content));

                if (response != null && response.IsSuccessful)
                {
                    
                    ChangeStatus24OnlineResponse changeStatus = JsonConvert.DeserializeObject<ChangeStatus24OnlineResponse>(response.Content);

 

                    if ((changeStatus != null))
                    {
                        if (changeStatus.responsecode.Equals("609"))
                        {
                            Log.Error(changeStatus.responsecode + " : " + changeStatus.responsemsg);
                            return false;
                        }else if (changeStatus.responsecode.Equals("1"))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }

                return false;

            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public async Task<CurrentInternetUsage> GetSubscriberCurrentUsageDetails(string accountId)
        {
            CurrentInternetUsage currentInternetUsage = null;
            try
            {
                string baseurl = _settingsReader.Get24OnlineBaseUrl();

                var options = new RestClientOptions(baseurl + "service/UserService/myaccountusercurrentusagedetails");
                var client = new RestClient(options);
                var request = new RestRequest("");


                request.AddHeader("username", _settingsReader.Get24OnlineUsername());
                request.AddHeader("password",_settingsReader.Get24OnlinePassword());

                var body = new
                {
                    username = accountId
                };

                var jsonBody = JsonConvert.SerializeObject(body);

                request.AddJsonBody(jsonBody,false);

                var response = await client.PostAsync(request);

                if (response != null && response.IsSuccessful)
                {
                    currentInternetUsage = JsonConvert.DeserializeObject<CurrentInternetUsage>(response.Content);                  
                }             
                return currentInternetUsage;

            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
