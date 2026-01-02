
using FirebaseAdmin.Messaging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.Models.SymBiosBroadband;
using SymBiosBroadbandAPI2.Utility;
using System.Text;

namespace SymBiosBroadbandAPI2.Repository
{

    public class IUserServiceImpl : IUserService
    {

        private readonly ApplicationDBContext _context;

        private readonly SymBiosBroadbandBillsNotifierContext _billsNotifierContext;

        private readonly SYMBIOSBROADBANDContext _symbiosBroadbandContext;

        private readonly IConfiguration _configuration;

        private readonly SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext _MULTILOCATIONSContext;

        private readonly MessagingUtility _messagingUtility;

        private readonly SettingsReader _settingsReader;

        private IServiceScopeFactory _serviceScopeFactory;
        public IUserServiceImpl(ApplicationDBContext context, SymBiosBroadbandBillsNotifierContext billsNotifierContext, SYMBIOSBROADBANDContext symbiosBroadbandContext, IConfiguration configuration, SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext MULTILOCATIONSContext,MessagingUtility messagingUtility,SettingsReader settingsReader, IServiceScopeFactory serviceScopeFactory)
        {
            _context = context;
            _billsNotifierContext = billsNotifierContext;
            _symbiosBroadbandContext = symbiosBroadbandContext;
            _configuration = configuration;
            _MULTILOCATIONSContext = MULTILOCATIONSContext;
            _messagingUtility = messagingUtility;
            _settingsReader = settingsReader;
            _serviceScopeFactory = serviceScopeFactory;
        }


        public async Task<UserCurrentActiveBillPlan> FetchActiveBillPlans(string userid)
        {
            try
            {

                Userbillinginfo result = CurrentUserBillPlan(userid);
                var billPlans = await _context.Billplans.OrderByDescending(bp=>bp.Mrate)
                    .Where(bp => bp.Status.Equals("A") && !bp.Billplanid.Contains("LL")).ToListAsync();

                List<AddonMasterDTO> ottAddons = await GetActiveOTTByBillPlanId(result.Billplanid);

                string addons = string.IsNullOrEmpty(result.Ottaddon)?result.Ottaddon: result.Ottaddon.Trim();

           // This is a temporary solution

                if (result.Billplanid.Contains("Starter"))
                {
                    result.Billplanid = "Starter022025";
                }else if (result.Billplanid.Contains("Standard"))
                {
                    result.Billplanid = "Standard022025";
                }
                else if (result.Billplanid.Contains("Premium"))
                {
                    result.Billplanid = "Premium022025";
                }
                else if (result.Billplanid.Contains("SuperPremium"))
                {
                    result.Billplanid = "SuperPremium022025";
                }
                else if (result.Billplanid.Contains("Essential"))
                {
                    result.Billplanid = "Essential022025";
                }
                else if (result.Billplanid.Contains("Incredible"))
                {
                    result.Billplanid = "Incredible022025";
                }
                else if (result.Billplanid.Contains("Ultimate"))
                {
                    result.Billplanid = "Ultimate022025";
                }


                return new UserCurrentActiveBillPlan { CurrentActiveBillPlan = result.Billplanid, CurrentActiveOTTAddon = result.Ottaddon, ActiveBillPlans = billPlans,OTTPlans = ottAddons  };
               
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<AddonMasterDTO>> GetActiveOTTByBillPlanId(string billplanId)
        {
            List<AddonMasterDTO> addonMastersList = new List<AddonMasterDTO>();
            try
            {
                List<SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.AddonMaster> addonMaster = await _MULTILOCATIONSContext.AddonMasters.Where((aom) => aom.ApplicablePlans.Contains(billplanId)).ToListAsync();

                if (addonMaster.Count > 0)
                {
                    foreach (SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.AddonMaster addon in addonMaster)
                    {
                        addonMastersList.Add(new AddonMasterDTO
                        {
                            AddOnId = addon.AddOnId,
                            AddonServiceName = addon.AddonServiceName,
                            Remarks = addon.Remarks
                        });
                    }
                }

                return addonMastersList;

            }
            catch (Exception e)
            {
                throw;
            }

        }

        protected Userbillinginfo CurrentUserBillPlan(string userid)
        {
            try
            {

                var result = _context.Userbillinginfos.Where(ub => ub.Userid.Equals(userid)).FirstOrDefault();

                if (result == null)
                {
                    throw new DataNotFoundException("No User Found");
                }
                return result;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IEnumerable<PaymentDTO>> FetchPaymentDetails(string userId)
        {
            string[] locations = { "DMP", "LKB", "MKG", "KOH" };
            IEnumerable<PaymentDTO> paymentDetails = null;
            try
            {

                DateTime date24MonthsAgo = DateTime.Now.AddMonths(-24);

                if (locations.Any(loc=>userId.Contains(loc)))
                {
                    paymentDetails = await _context.Receiptdetails
                   .Where(rd => rd.Userid.Equals(userId) && rd.Modon > date24MonthsAgo)
                   .Join(_context.Subscriberledgers,
                        receiptdetail => receiptdetail.Receiptid,
                        Subscriberledger => Subscriberledger.Instrumentid,
                        (receiptdetail, Subscriberledger) => new PaymentDTO
                        {
                            PaymentDate = receiptdetail.Paymentdate,
                            ModeOn = receiptdetail.Modon,
                            ReceiptId = receiptdetail.Receiptid,
                            Instrument = receiptdetail.Instrument,
                            Specifications = Subscriberledger.Specifications,
                            Amount = Math.Round(Convert.ToDouble(receiptdetail.Amount), 2)
                        })
                   .OrderBy(rd => rd.ModeOn)

                   .ToListAsync();
                }
                else
                {
                    paymentDetails = await _MULTILOCATIONSContext.Receiptdetails
                   .Where(rd => rd.Userid.Equals(userId) && rd.Modon > date24MonthsAgo)
                   .Join(_MULTILOCATIONSContext.Subscriberledgers,
                        receiptdetail => receiptdetail.Entryreceiptid,
                        Subscriberledger => Subscriberledger.Instrumentid,
                        (receiptdetail, Subscriberledger) => new PaymentDTO
                        {
                            PaymentDate = receiptdetail.Paymentdate,
                            ModeOn = receiptdetail.Modon,
                            ReceiptId = receiptdetail.Entryreceiptid,
                            Instrument = receiptdetail.Instrument,
                            Specifications = Subscriberledger.Specifications,
                            Amount = Math.Round(Convert.ToDouble(receiptdetail.Amount), 2)
                        })
                   .OrderBy(rd => rd.ModeOn)

                   .ToListAsync();
                }
               
                if (!paymentDetails.Any())
                {
                    throw new DataNotFoundException("No corresponding  data found");
                }
                return paymentDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PaymentReceiptDTO> FetchReceiptDetailsByReceiptId(string receiptId, string branchID)
        {
            PaymentReceiptDTO receiptdetail = null;
            string[] locations = { "DMP", "LKB", "MKG", "KOH" };
            try
            {
                // var timeout = Task.Delay(TimeSpan.FromSeconds(10));
                PaymentReceiptDTO payment = null;
                if (locations.Any(loc => branchID.Contains(loc)))
                {
                  payment =  await (from sl in _context.Subscriberledgers
                           where sl.Instrumentid.Equals(receiptId)
                           join rd in _context.Receiptdetails on sl.Instrumentid equals rd.Receiptid
                           join um in _context.Usermasters on sl.Userid equals um.Userid
                           select new PaymentReceiptDTO
                           {
                               UserId = sl.Userid,
                               PaymentSpecification = sl.Specifications,
                               ReceiptNumber = rd.Receiptnumber,
                               ReceiptId = rd.Receiptid,
                               Paymentdate = rd.Paymentdate,
                               Amount = Math.Round(Convert.ToDouble(rd.Amount), 2),
                               Name = um.Name

                           }).FirstOrDefaultAsync();
                }
                else
                {
                    payment = await (from sl in _MULTILOCATIONSContext.Subscriberledgers
                                     where sl.Instrumentid.Equals(receiptId)
                                     join rd in _MULTILOCATIONSContext.Receiptdetails on sl.Instrumentid equals rd.Entryreceiptid
                                     join um in _MULTILOCATIONSContext.Usermasters on sl.Userid equals um.Userid
                                     select new PaymentReceiptDTO
                                     {
                                         UserId = sl.Userid,
                                         PaymentSpecification = sl.Specifications,
                                         ReceiptNumber = rd.Receiptnumber,
                                         ReceiptId = rd.Entryreceiptid,
                                         Paymentdate = rd.Paymentdate,
                                         Amount = Math.Round(Convert.ToDouble(rd.Amount), 2),
                                         Name = um.Name

                                     }).FirstOrDefaultAsync();
                }

                //var receiptDetail = Task.Run(async () =>
                //{

                //    return await (from sl in _context.Subscriberledgers
                //                  where sl.Instrumentid.Equals(receiptId)
                //                  join rd in _context.Receiptdetails on sl.Instrumentid equals rd.Receiptid
                //                  join um in _context.Usermasters on sl.Userid equals um.Userid
                //                  select new PaymentReceiptDTO
                //                  {
                //                      UserId = sl.Userid,
                //                      PaymentSpecification = sl.Specifications,
                //                      ReceiptNumber = rd.Receiptnumber,
                //                      ReceiptId = rd.Receiptid,
                //                      Paymentdate = rd.Paymentdate,
                //                      Amount = Math.Round(Convert.ToDouble(rd.Amount), 2),
                //                      Name = um.Name

                //                  }).FirstOrDefaultAsync();
                //});

                //var completedTask = await Task.WhenAny(receiptDetail, timeout);

                //if (completedTask == timeout)
                //{
                //    throw new Exception("Request Time Out! Please Try again");
                //}
                //else
                //{
                //    receiptdetail = await receiptDetail;

                //}
                if (payment == null)
                {
                    throw new DataNotFoundException("No Correspond Data Found");
                }
                return payment;
            }

            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Servicecallrecord>> FetchServiceCallRecord(string userid)
        {
            try
            {
                IEnumerable<Servicecallrecord> servicecallrecords = await _context.Servicecallrecords
                    .Where(sr => sr.Userid.Equals(userid))
                    .OrderByDescending(rd => rd.Modon)
                    .Take(10)
                    .Select(rd => new Servicecallrecord
                    {
                        Issueid = rd.Issueid,
                        Issue = rd.Issue,
                        Issuecause = rd.Issuecause,
                        Issuereporteddatetime = rd.Issuereporteddatetime,
                        Issueresolveddatetime = rd.Issueresolveddatetime,
                        Supporttype = rd.Supporttype,
                        Status = rd.Status
                    })
                    .ToListAsync();

                return servicecallrecords;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<UserDetailsDTO> GetUserDetails(string userId)
        {

            try
            {


                var user = IsUserExist(userId);

                if (user == null)
                {
                    throw new UserNotFoundException($"No Content Found For UserId {userId}");
                }


                var billPdf = await _billsNotifierContext.MailQueues
                    .Where(x => x.Userid.Equals(userId))
                    .Select(mq => mq.BillFileUrlName)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(billPdf))
                {
                    billPdf = null;
                }

                var userDetails = await (from bd in _context.Billdetails
                                         join ubi in _context.Userbillinginfos on bd.Userid equals ubi.Userid
                                         join ud in _context.Usermasters on bd.Userid equals ud.Userid
                                         join bp in _context.Billplans on ubi.Billplanid equals bp.Billplanid
                                         where bd.Userid == userId && bd.Billdate == _context.Billdetails
                              .Where(x => x.Userid == userId)
                              .Max(x => x.Billdate)
                                         select new UserDetailsDTO
                                         {
                                             Billdate = bd.Billdate,
                                             Lastdateofpayment = bd.Lastdateofpayment,
                                             Packagename = bp.Packagename,
                                             BillNumber = bd.Billnumber,
                                             MRATE = bp.Mrate,
                                             EmailID = ud.Emailid,
                                             MobileNumber = ud.Mobilenumber,
                                             Name = ud.Name,
                                             UserId = ud.Userid, 
                                             //Status = ud.Status == "A" ? "Active" : ud.Status == "P" ? "Pending" : ud.Status == "C" ? "Completed" : ud.Status == "T" ? "Temporary Disconnected" : "Unknown",
                                             Status = ud.Status == "A" ? "Active" : "Inactive",
                                             BillAmount = Math.Round(Convert.ToDouble(bd.Totaloutstanding), 2).ToString()
                                         }).FirstOrDefaultAsync();

                if (userDetails == null)
                {
                    throw new DataNotFoundException("No Content Found");
                }

                var totalBalance = await _context.Subscriberledgers.Where(um => um.Userid.Equals(userId))
                                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                userDetails.BILLPDF = billPdf;
                userDetails.Totaloutstanding =Convert.ToDouble(totalBalance);

                return userDetails;
            }
            catch (Exception e)
            {

                throw;
            }

        }

        protected Usermaster IsUserExist(string userid)
        {
            return _context.Usermasters.FirstOrDefault(um => um.Userid.Equals(userid));
        }

        public async Task<string> UpdateUserBillPlans(string userId, UserBillingInfoDTO userBillingInfoDTO)
        {

            string message = string.Empty;

            try
            {

                Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBillPlanChangeRequest billPlanChangeRequest = new Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBillPlanChangeRequest
                {
                    Userid = userId,
                    Currentbillplan = userBillingInfoDTO.OldBillPlanId,
                    Requestedbillplan = userBillingInfoDTO.NewBillPlanId,
                    Status = "PENDING",
                    Requestdate = DateTime.Now,
                };

                await _MULTILOCATIONSContext.MobileAppBillPlanChangeRequests.AddAsync(billPlanChangeRequest);

                int rowAffected = await _MULTILOCATIONSContext.SaveChangesAsync();

                DateTime requestDate = DateTime.ParseExact(userBillingInfoDTO.RequestedDate, "yyyy-MM-dd HH:mm:ss", null);

                if (rowAffected < 1)
                {
                    throw new Exception("Unable to Save data to Database");
                }
                else
                {
                    message = "Your Request has been Registered.";
                }

                try
                {


                    var notificationMaster = await _MULTILOCATIONSContext.Mailnotifications.Where(m => m.Event.Equals("CHANGE_BILL_PLAN"))
                         .Select(sm => new
                         {
                             EmailId = sm.Ccemails,
                             Whatsappnumber = sm.Whatsappnumbers
                         }).FirstOrDefaultAsync();


                    if (notificationMaster != null)
                    {
                        if (!string.IsNullOrEmpty(notificationMaster.EmailId))
                        {
                            string emailIds = notificationMaster.EmailId.ToString();
                            string emailTemplate = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "update_plans.html");
                            string emailBody = await File.ReadAllTextAsync(emailTemplate);
                            emailBody = emailBody.Replace("[userid]", userId).Replace("[newbillplan]", userBillingInfoDTO.NewBillPlanId).Replace("[oldbillplan]", userBillingInfoDTO.OldBillPlanId).Replace("[date]", requestDate.ToString("dd MMMM yyyy HH:mm tt"));
                            await _messagingUtility.SendPrimaryEmail(emailIds, emailBody, $"Bill Plan Change Request Against {userId}");

                        }

                        if (!string.IsNullOrEmpty(notificationMaster?.Whatsappnumber))
                        {
                            string[] whatsappnumbers = notificationMaster?.Whatsappnumber.Split(",");

                            if (whatsappnumbers.Length > 0)
                            {
                                foreach (var item in whatsappnumbers)
                                {
                                    string watiMessagingUrl = _settingsReader.GetWatiBaseUrl() + "sendTemplateMessage?whatsappNumber=" + item;
                                    WhastappRequestBody requestBody = new WhastappRequestBody
                                    {
                                        template_name = "change_billplan_notification",
                                        broadcast_name = "change_billplan_notification",
                                        parameters = new List<WhatsappRequestParams>
                           {
                                new WhatsappRequestParams
                                {
                                    name = "userid",
                                    value = userId
                                },
                                new WhatsappRequestParams
                                {
                                    name = "oldbillplan",
                                    value = userBillingInfoDTO.OldBillPlanId
                                },
                                new WhatsappRequestParams
                                {
                                    name = "newbillplan",
                                    value = userBillingInfoDTO.NewBillPlanId
                                },
                                new WhatsappRequestParams
                                {
                                    name = "date",
                                    value =requestDate.ToString("dd MMMM yyyy HH:mm tt")
                                }
                           }

                                    };
                                    await _messagingUtility.SendWhatsappNotification(watiMessagingUrl, requestBody);
                                }

                            }
                        }
                    }

                }catch(Exception ex)
                {
                    Log.Information("BillPlanNotificationFailed : " +ex.ToString() );  
               }

              
                return message ;
            }

            catch (Exception e)
            {
                throw;
            }

        }

        public async Task<string> FetchDynamicBillPDF(string billNumber, string billCycleId, string userId)
        {

            try
            {

                DateTime currentDate = DateTime.Now;

                int currentMonth = currentDate.Month;
                
                string BillPDF = string.Empty;

                DateTime billCycle = DateTime.ParseExact(billCycleId, "yyyy-MM-dd HH:mm:ss", null);

                int billCycleMonth = billCycle.Month;

                if (billCycleMonth == currentMonth)
                {
                    BillPDF = await _billsNotifierContext.MailQueues
                        .Where(mq => mq.BillNumber.Equals(billNumber) && mq.Userid.Equals(userId))
                        .Select(mq => mq.BillFileUrlName)
                        .FirstOrDefaultAsync();
                }
                else
                {
                    BillPDF = await _billsNotifierContext.MailQueueArchives
                            .Where(mq => mq.BillNumber.Equals(billNumber) && mq.Userid.Equals(userId))
                            .Select(mq => mq.BillFileUrlName)
                            .FirstOrDefaultAsync();

                }

                if (string.IsNullOrEmpty(BillPDF))
                {
                    throw new DataNotFoundException("No BILL PDF Found For " + billNumber);
                }

                return BillPDF;
            }
            catch (Exception e)
            {
                throw;
            }

        }

        private DateTime FirstDayOfMonthFromDateTime(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, 1);
        }

        private DateTime LastDayOfMonthFromDateTime(DateTime dateTime)
        {
            DateTime firstDayOfTheMonth = new DateTime(dateTime.Year, dateTime.Month, 1);
            return firstDayOfTheMonth.AddMonths(1).AddDays(-1);
        }

        Task<object[]> IUserService.GetSubscriberCurrentMonthInternetUsage(string userid)
        {
            throw new NotImplementedException();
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
                    Data = request.Data,
                    Topic = "all"
                };

                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);

                return response;
            }
            catch (Exception e)
            {
                throw;
            }

        }

        public async Task<List<BillDetailsDTO>> GetSubscriberBillsForLast11Months(string userid)
        {
            try
            {
               // userid = "DMP-SCLX7200";
                List<BillDetailsDTO> billDetails = await _context.Billdetails.
                    Where((a) => a.Userid.Equals(userid) && (a.Billdate > DateTime.Now.AddMonths(-11) || a.Billdate == null)
                    && (a.Iscancelled == null || a.Iscancelled != true))
                    .OrderByDescending((a) => a.Billdate)
                    .Select(a => new BillDetailsDTO
                    {
                        BillNumber = a.Billnumber,
                        BillDate = a.Billdate,
                        PaymentMode = a.Paymentmode,
                        TotalOutstanding = Math.Round(Convert.ToDouble(a.Totaloutstanding),2),
                        LastDateOfPayment = a.Lastdateofpayment,
                        FirstBill = a.Firstbill,
                        BillEndDate = a.Billenddate,
                        IsCancelled = a.Iscancelled
                      
                    }).ToListAsync();

                if(billDetails.Count < 1 || billDetails == null)
                {
                    throw new DataNotFoundException("Error Fetching subscriber Bill Details");
                }

                return billDetails;
            }catch(Exception e)
            {
                throw;
            }
        }

        public async Task<string> AddFeedback(Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFeedback mobileAppFeedback)
        {
            string response = string.Empty;
            try
            {
                await _MULTILOCATIONSContext.MobileAppFeedbacks.AddAsync(mobileAppFeedback);
                int result = await _MULTILOCATIONSContext.SaveChangesAsync();

                if (result > 0)
                {
                    response = "Feedback Added Successfully";
                }
                else
                {
                    throw new Exception("Failed adding feedback");
                }
                return response;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFaq>> GetFAQ()
        {
            try
            {

                List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFaq> mobileAppFaqs = await _MULTILOCATIONSContext.MobileAppFaqs.Where((faq)=>faq.Status.Equals("A")).ToListAsync();
                return mobileAppFaqs;
            }catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBanner>> GetActiveBanners()
        {
            try
            {
                List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBanner> activeBanners = await _MULTILOCATIONSContext.MobileAppBanners.Where(mb=>mb.Status.Equals("A")).ToListAsync();   
                return activeBanners;
            }catch(Exception e)
            {
                throw;
            }
        }

        public async Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.Issuescategorymobileapp>> GetIssueCategory()
        {
            try
            {
                var issueCategories = await _MULTILOCATIONSContext.Issuescategorymobileapps.ToListAsync();
                return issueCategories;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> AddServiceRequestRecord(RaiseServiceRequestDTO serviceRequestDTO,string userid, string name)
        {
            string message =string.Empty;
            string maxIssueId = string.Empty;

           
            try
            {

                //string issueType = _MULTILOCATIONSContext.Issuescategorymobileapps.Where(sr=>sr.Id==serviceRequestDTO.IssueId).Select(sr=>sr.Type).FirstOrDefault();

                string text1 = "";
                text1 = ((!userid.Contains("-SCLX")) ? userid.Remove(5) : userid.Remove(3));

                string newIssueId = string.Empty;

                if(text1.Length > 3)
                {
                    int issueId = _MULTILOCATIONSContext.Servicecallrecords.Where(sc => sc.Issueid.Contains(text1))
                                 .Select(sc => Convert.ToInt32(sc.Issueid.Substring(7, 5))) // Extract and convert the substring to int
                                 .Max();

                     maxIssueId = (issueId + 1).ToString();

                    if (string.IsNullOrEmpty(maxIssueId))
                    {
                        newIssueId = text1 + "SR"+ "100001";

                    }
                    else
                    {
                        newIssueId = text1 + "SR" + maxIssueId;
                    }
                }
                else
                {
                    int issueId = _context.Servicecallrecords.Where(sc => sc.Issueid.StartsWith("SRV"))
                                 .Select(sc => Convert.ToInt32(sc.Issueid.Substring(3, 5))) // Extract and convert the substring to int
                                 .Max();

                    maxIssueId = (issueId + 1).ToString();

                    newIssueId = "SRV";

                    if (string.IsNullOrEmpty(maxIssueId))
                    {
                        newIssueId += "100001";

                    }
                    else
                    {
                        newIssueId += maxIssueId;
                    }
                }

                string query = "INSERT INTO SERVICECALLRECORD (ISSUEID,USERID,ISSUEREPORTEDDATETIME,ISSUE,SYSTEMUSERID,STATUS,SOURCE,IMAGEFILENAME,REMARKS) VALUES (@ISSUEID,@USERID,@ISSUEREPORTEDDATETIME,@ISSUE,@SYSTEMUSERID,@STATUS,@SOURCE,@IMAGEFILENAME,@REMARKS)";


                var response = await _context.Database.ExecuteSqlRawAsync(query,
                       new SqlParameter("@ISSUEID", newIssueId),
                       new SqlParameter("@USERID", userid),
                       new SqlParameter("@ISSUEREPORTEDDATETIME", DateTime.Now),
                       new SqlParameter("@ISSUE", serviceRequestDTO.issue),
                       new SqlParameter("@SYSTEMUSERID", userid),
                       new SqlParameter("@STATUS", "TR"),
                       new SqlParameter("@SOURCE", "MOBILE"),
                       new SqlParameter("@IMAGEFILENAME", serviceRequestDTO.filename),
                       new SqlParameter("@REMARKS", serviceRequestDTO.remarks));



                if (response > 0)

                {

                    message = "SR Raised Successfully";

                    Log.Information("INSIDE");

                    _ = Task.Run(async () =>
                    {

                        Log.Information("INSIDE Task");

                        using (var scope = _serviceScopeFactory.CreateScope())
                        {

                            Log.Information("INSIDE Scope");

                            var messagingUtility = scope.ServiceProvider.GetRequiredService<MessagingUtility>();
                            var settingsReader = scope.ServiceProvider.GetRequiredService<SettingsReader>();
                            var connectinoStringResolver = scope.ServiceProvider.GetRequiredService<ConnectionStringResolver>();
                            var httpAccessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
                            var appleMultiContext = scope.ServiceProvider.GetRequiredService<Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext>();

                            List<Task> notificationTasks = new List<Task>();

                            string locationCode = userid.Contains("DMP") ? "DMP" : userid.Contains("KOH") ? "KOH" : userid.Contains("MKG") ? "MKG" : "AML";  

                            var connectionString = connectinoStringResolver.setConnectionString(locationCode);

                            Log.Information("con" + locationCode);

                            httpAccessor.HttpContext.Items["ConnString"] = connectionString;

                            var context = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
                            try
                            {
                                // send email to client
                                var notificationMaster = await context.Usermasters.Where(m => m.Userid.Equals(userid))
                                    .Select(sm => new
                                    {
                                        EmailId = sm.Emailid,
                                        Whatsappnumber = sm.Whatsappno,
                                        MobileNumber = sm.Mobilenumber
                                    }).FirstOrDefaultAsync();

                                Log.Information("notificationmaster : " + JsonConvert.SerializeObject(notificationMaster));

                                if (notificationMaster != null && !string.IsNullOrEmpty(notificationMaster.EmailId))
                                {
                                    string emailIds = notificationMaster.EmailId.ToString();

                                    string emailTemplate = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "SR_prerasie.html");

                                    string emailBody = await File.ReadAllTextAsync(emailTemplate);

                                    emailBody = emailBody.Replace("[issueid]", newIssueId).Replace("[tollfree]", settingsReader.GetTollfreeNumber());

                                    string subject = $"Acknowledgement of Your Service Request – #Ref Issue ID : {newIssueId}";

                                  notificationTasks.Add(messagingUtility.SendPrimaryEmail(notificationMaster.EmailId, emailBody, subject));

                                    Log.Information("INSIDE EMAIL");
                                    //await messagingUtility.SendPrimaryEmail(emailIds, emailBody, subject);
                                }

                                //send sms to client

                                if (notificationMaster != null && !string.IsNullOrEmpty(notificationMaster.MobileNumber))
                                {
                                    StringBuilder stringBuilder = new StringBuilder();
                                    stringBuilder.Append(settingsReader.GetPreSRSMS().Replace("[TICKETNO]", newIssueId));

                                   notificationTasks.Add(messagingUtility.SendSMS(stringBuilder.ToString(), notificationMaster.MobileNumber));

                                    //await messagingUtility.SendSMS(stringBuilder.ToString(), notificationMaster.MobileNumber);
                                }

                                //send email and whatsapp to cc
                                var ccNotification = await appleMultiContext.Mailnotifications.Where(m => m.Event.Equals("SR_PRE_RAISE"))
                                    .Select(sm => new
                                    {
                                        EmailId = sm.Ccemails,
                                        Whatsappnumber = sm.Whatsappnumbers,
                                        MobileNumber = sm.Mobilenumbers
                                    }).FirstOrDefaultAsync();

                                if (ccNotification != null)
                                {

                                    try
                                    {
                                        if (!string.IsNullOrEmpty(ccNotification.EmailId))
                                        {
                                            string emailIds = ccNotification.EmailId.ToString();

                                            string emailTemplate = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "SR_PreRaiseCC.html");

                                            string emailBody = await File.ReadAllTextAsync(emailTemplate);

                                            emailBody = emailBody.Replace("[issueid]", newIssueId).Replace("[username]", name).Replace("[userid]", userid);

                                            string subject = $"A New Service Request has been Raised – #Ref Issue ID : {newIssueId}";

                                           notificationTasks.Add(messagingUtility.SendPrimaryEmail(ccNotification.EmailId, emailBody, subject));

                                            //await messagingUtility.SendPrimaryEmail(emailIds, emailBody, subject);

                                        }

                                        if (!string.IsNullOrEmpty(ccNotification.Whatsappnumber))
                                        {
                                            string[] whatsappnumbers = ccNotification?.Whatsappnumber.Split(",");

                                            if (whatsappnumbers.Length > 0)
                                            {
                                                foreach (var number in whatsappnumbers)
                                                {
                                                    string url = settingsReader.GetWatiBaseUrl() + "sendTemplateMessage?whatsappNumber=" + number;

                                                    WhastappRequestBody requestBody = new WhastappRequestBody
                                                    {
                                                        template_name = "preraise_sr",
                                                        broadcast_name = "preraise_sr",
                                                        parameters = new List<WhatsappRequestParams>
                                            {
                                               new WhatsappRequestParams
                                               {
                                                 name = "userid",
                                                 value = userid
                                               },
                                               new WhatsappRequestParams
                                               {
                                                 name = "issueid",
                                                 value = newIssueId
                                               },
                                               new WhatsappRequestParams
                                               {
                                                 name = "name",
                                                 value = name
                                               }
                                           }

                                                    };

                                                    Log.Information("requestWhatsappBody " + JsonConvert.SerializeObject(requestBody));

                                                    notificationTasks.Add(messagingUtility.SendWhatsappNotification(url, requestBody));
                                                    
                                                }
                                            }


                                        }

                                        await Task.WhenAll(notificationTasks);
                                    
                                        Log.Information("Notifications Sent Successfully");

                                    }

                                    catch (Exception ex)
                                    {
                                        Log.Information("SRRaisedNotificationFailed " + ex.ToString());
                                    }

                                }

                            }
                            catch (Exception ex)
                            {
                                Log.Information("SRRaisedNotificationFailed : " + ex.ToString());
                            }

                        }

                    });



                }
                else
                {
                    throw new Exception("Service Request :: Failed Raising SR");
                }
                return message;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ServiceRequestRecordsDTO> FetchLatest10ServiceRecords(string userid)
        {
            bool IsPending = false;
            string message = string.Empty;
            try
            {

                DateTime today = DateTime.Today;

                // Subtract one year from today's date
                DateTime oneYearAgo = today.AddYears(-1);

                List<Servicecallrecord> servicecallrecords = await _context.Servicecallrecords.Where(s => s.Userid.Equals(userid) && s.Issuereporteddatetime > oneYearAgo)
                    .OrderByDescending(s => s.Issuereporteddatetime)
                    .Select(s=>new Servicecallrecord
                    {
                        Issueid = s.Issueid,
                        Userid = s.Userid,
                        Issue = s.Issue,
                        Issuereporteddatetime = s.Issuereporteddatetime,
                        Issueresolveddatetime = s.Issueresolveddatetime,
                        Issuecause = s.Issuecause,
                        Status = s.Status.Equals("TR") ? "Issue Raised" : s.Status.Equals("F") ? "Fixed" : s.Status.Equals("U") ? "Under Process" : s.Status.Equals("R") ? "Closed" : s.Status, 
                    }).ToListAsync();

                if (servicecallrecords.Any())
                {

                    IsPending = servicecallrecords[0].Status.Equals("Issue Raised") || servicecallrecords[0].Status.Contains("Under Process");

                }

                if (IsPending)
                {
                    message = "Your service request is currently being processed. Please try again once the issue has been resolved";
                }

                ServiceRequestRecordsDTO serviceRequestRecords = new ServiceRequestRecordsDTO
                {
                    Servicecallrecords = servicecallrecords,
                    IsPending = IsPending,
                    Message = message
                };

                return serviceRequestRecords;
                
            }catch(Exception e)
            {
                throw;
            }
        }
    }
}
