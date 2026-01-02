
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;
using Message = FirebaseAdmin.Messaging.Message;
namespace SymBiosBroadbandAPI2.Repository
   
{
    public class PushNotificationService : IPushNotification
    {

        private readonly APPLE_MULTILOCATIONSContext _context;

        public PushNotificationService(APPLE_MULTILOCATIONSContext context)
        {
            _context = context;
        }
        public async Task<string> SaveFCMToken(PushNotificationMaster pushNotification)
        {
            string response = string.Empty;
            int result = 0;
            try
            {

                List<PushNotificationMaster> dataFromDB = await _context.PushNotificationMasters
                    .Where(x => x.Userid.Equals(pushNotification.Userid)).ToListAsync();        

                if (dataFromDB != null && dataFromDB.Any())
                {
                    // Check if the token already exists for this user
                    bool tokenExists = dataFromDB.Any(x => x.Fcmtoken.Equals(pushNotification.Fcmtoken));

                    if (!tokenExists)
                    {
                        // Add the new token for the same user
                        _context.PushNotificationMasters.Add(pushNotification); 
                        result = await _context.SaveChangesAsync();

                        if (result > 0)
                        {
                            response = "New Device Token Saved Successfully";
                        }
                        else
                        {
                            response = "ERROR Saving Token!";
                        }
                    }
                    else
                    {
                        response = "Token already exists for this user/device.";
                    }
                }
                else
                {
                    _context.PushNotificationMasters.Add(pushNotification);
                    result = await _context.SaveChangesAsync();
                    if (result > 0)
                    {
                        response = "Data Saved Successfully";
                    }
                    else
                    {
                        response = "ERROR Saving data !";
                    }
               }
               
                
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> UpdateFCMToken(PushNotificationMaster pushNotification)
        {
            string response = string.Empty;
            try
            {
                PushNotificationMaster dataFromDB = await _context.PushNotificationMasters.FindAsync(pushNotification.Userid);

                if (dataFromDB == null)
                {
                    string res = await SaveFCMToken(pushNotification);
                    if (res.Contains("Successfully"))
                    {

                        response = "Data has been saved";
                    }
                }
                else
                {
                    dataFromDB.Fcmtoken = pushNotification.Fcmtoken;
                    int result = await _context.SaveChangesAsync();

                    if (result > 0)
                    {
                        response = "FCM token has been updated";
                    }
                    else
                    {
                        response = "Fcm Token update failed";
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> SentPushNotificationToAll(PushNotificationRequest request)
        {
            try
            {
                var message = new Message
                {
                    Notification = new Notification
                    {
                        Title = request.Title,
                        Body = request.Body,
                        
                    },
                    Android = new AndroidConfig
                    {
                        Notification = new AndroidNotification
                        {
                            ChannelId = "high-importance",  // Add your actual channel ID here
                            Sound = "default"
                        }
                    },
                    Data = request.Data,
                    Topic = "all-users"
                };

                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);

                return response;
            }
            catch (Exception e)
            {
                throw;
            }

        }

        public async Task<string> SendPushNoticationBasedOnLocation(PushNotificationRequest request)
        {
            string result = string.Empty;
            try
            {
                IEnumerable<PushNotificationMaster> pushNotifications = await _context.PushNotificationMasters
                    .Where(pn => request.Location.Contains(pn.Locationcode)).ToListAsync();

                if (pushNotifications.Any())
                {
                    var tokens = pushNotifications.SelectMany(pn => pn.Fcmtoken.Split(",")).Distinct().ToList();

                    var multicastMessage = new MulticastMessage
                    {
                        Notification = new Notification
                        {
                            Title = request.Title,
                            Body = request.Body
                        },
                        Android = new AndroidConfig
                        {
                            Notification = new AndroidNotification
                            {
                                ChannelId = "high-importance",  // Add your actual channel ID here
                                Sound  = "default"
                            }
                        },
                        Data = request.Data,
                        Tokens = tokens
                    };

                    var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(multicastMessage);

                    List<string> failedTokens = response.Responses
                                               .Select((r, i) => new { Response = r, Token = tokens[i] })
                                               .Where(x => !x.Response.IsSuccess)
                                               .Select(x => x.Token)
                                               .ToList();

                    if (failedTokens.Any())
                    {
                        foreach (var token in failedTokens)
                        {
                            var pushNotificationsToRemove = await _context.PushNotificationMasters
                                .Where(pn => pn.Fcmtoken.Contains(token))
                                .ToListAsync();

                            _context.PushNotificationMasters.RemoveRange(pushNotificationsToRemove);

                            await _context.SaveChangesAsync();
                        }
                    }
                    result = "Push Notifications Sent Successfully";
                }
                else
                {
                    result = "No Users Found";
                }
                return result;
            }
            catch (FirebaseMessagingException ex)
            {
                return "Failed Sending Push Notification";
            }
            catch (Exception e)
            {
                return "Faield Sending Push Notification";
            }

        }

        public async Task<string> SendPushNotification(PushNotificationRequest request, string userId)
        {
            string message = string.Empty;
            try
            {
                IEnumerable<PushNotificationMaster> pushNotificationMasters = await _context.PushNotificationMasters.Where(p=>p.Userid.Equals(userId.ToUpperInvariant())).ToListAsync();

                if (pushNotificationMasters.Any())
                {
                    var tokens = pushNotificationMasters.Select(p=>p.Fcmtoken).Distinct().ToList();

                    var multicastMessage = new MulticastMessage
                    {
                        Notification = new Notification
                        {
                            Title = request.Title,
                            Body = request.Body,
                        },
                        Android = new AndroidConfig
                        {
                            Notification = new AndroidNotification
                            {
                                ChannelId = "high-importance",
                                Sound = "default",
                                Priority = NotificationPriority.HIGH
                            }
                        },
                        Data = request.Data,
                        Tokens = tokens
                    };

                    var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(multicastMessage);

                    List<string> failedTokens = response.Responses.Select((r,i)=>new {Response = r,Token = tokens[i]})
                                                .Where(x=>!x.Response.IsSuccess)
                                                .Select(x=>x.Token)
                                                .ToList();
                    if (failedTokens.Any())
                    {
                        foreach(var token in failedTokens)
                        {
                            var pushNotificationsToRemove = await _context.PushNotificationMasters
                              .Where(pn => pn.Fcmtoken.Contains(token))
                              .ToListAsync();

                            _context.PushNotificationMasters.RemoveRange(pushNotificationsToRemove);

                            await _context.SaveChangesAsync();
                        }
                    }
                    message = "Notification Sent Successfully";
                }
                else
                {
                    message = "No User Found";
                }
                return message;
            }
            catch (FirebaseMessagingException ex)
            {
                Log.Error(ex.ToString());
                return "Failed Sending Push Notification";
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return "Failed Sending Push Notification";
            }
        }
    }
}
