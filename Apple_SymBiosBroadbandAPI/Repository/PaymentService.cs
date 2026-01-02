
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Paytm;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;
using SymBiosBroadbandAPI2.PasswordSecurity;
using SymBiosBroadbandAPI2.Utility;
using System.Text;


namespace SymBiosBroadbandAPI2.Repository
{
    public class PaymentService : IPaymentService
    {

        private readonly IConfiguration _configuration;

        private readonly SymBiosBroadbandBillsNotifierContext _symBiosBroadbandBillsNotifier;

        private IUnitOfWork _unitOfWork;

        private readonly ApplicationDBContext _applicationDbContext;

        private readonly BillPayment _billpayment;

        private readonly MessagingUtility _messagingUtility;

        private readonly SettingsReader _settingsReader;

        private readonly APPLE_MULTILOCATIONSContext _multiContext;

        public PaymentService(IConfiguration configuration,SymBiosBroadbandBillsNotifierContext context,IUnitOfWork unitOfWork,ApplicationDBContext applicationDBContext,BillPayment billPayment,MessagingUtility messagingUtility,SettingsReader settingsReader,APPLE_MULTILOCATIONSContext context1)
        {
            this._configuration = configuration;
            this._symBiosBroadbandBillsNotifier = context;
            _unitOfWork = unitOfWork;
            _applicationDbContext = applicationDBContext;
            _billpayment = billPayment;
            _messagingUtility = messagingUtility;
            _settingsReader = settingsReader;
            _multiContext = context1;
        }
        public async Task<object> GenerateTransactionToken(PaymentTransactionDTO paymentTransactionDTO,string userID,string gateway)
        {
            string transactionToken = string.Empty;
            try
            {


                string orderId = userID.Replace("-", "").Trim() + DateTime.Now.ToString("yyyyMMddhhmmss");
                string amount = ValidateAmount(paymentTransactionDTO.Amount);
             

                Dictionary<string, object> body = new Dictionary<string, object>();
                Dictionary<string, string> head = new Dictionary<string, string>();
                Dictionary<string, object> requestBody = new Dictionary<string, object>();
                Dictionary<string, string> txnAmount = new Dictionary<string, string>();
                Dictionary<string, string> userInfo = new Dictionary<string, string>();
                List<Dictionary<string, object>> enablePaymentMode = new List<Dictionary<string,object>>();

                List<string> channels = new List<string>();
                channels.Add("UPI");
                channels.Add("UPIPUSH");

                List<string> banks = new List<string>();
                banks.Add("ICICI");
                banks.Add("SBI");

                List<string> mode = new List<string>() {"UPI"};

                Dictionary<string,object> paymentMode = new Dictionary<string, object>();

                paymentMode.Add("mode","UPI");
                paymentMode.Add("channels",channels);
                paymentMode.Add("banks",banks);



                enablePaymentMode.Add(paymentMode);

                txnAmount.Add("value", amount);
                txnAmount.Add("currency", "INR");

                userInfo.Add("custId", userID);
                userInfo.Add("Email", paymentTransactionDTO.EmailId);
                userInfo.Add("Mobile", paymentTransactionDTO.MobileNumber);
                userInfo.Add("Username", paymentTransactionDTO.UserName);

                body.Add("requestType", "Payment");

                //---------For PRODUCTION-------------
                body.Add("mid", _configuration.GetSection("PaytmCredentials:MerchantId").Value);

                //----------For STAGING----------------
               // body.Add("mid", _configuration.GetSection("PaytmCredentials:STAGING_MerchantId").Value);

               // body.Add("websiteName", "WEBSTAGING"); 
                body.Add("websiteName", "DEFAULT");
                body.Add("orderId", orderId);
                body.Add("txnAmount", txnAmount);
                body.Add("userInfo", userInfo);


                //--------PRODCUTION----------------
                string callbackUrl = $"{_configuration.GetSection("PaytmCredentials:CALLBACK_URL").Value}{orderId}"; 
                
                //-------STAGING------------------
               // string callbackUrl = $"{_configuration.GetSection("PaytmCredentials:CALLBACK_URL_STAGING").Value}{orderId}";
              //  body.Add("enablePaymentMode", paymentMode);
                body.Add("callbackUrl", callbackUrl );

                //Generate Checksum ---PRODUCTION
                 string paytmChecksum = Checksum.generateSignature(JsonConvert.SerializeObject(body), _configuration.GetSection("PaytmCredentials:MerchantKey").Value);

                //Generate Checksum ---STAGING
               // string paytmChecksum = Checksum.generateSignature(JsonConvert.SerializeObject(body), _configuration.GetSection("PaytmCredentials:STAGING_MerchantKey").Value);
                head.Add("signature", paytmChecksum);

                requestBody.Add("body", body);
                requestBody.Add("head", head);

                var testBody = JsonConvert.SerializeObject(requestBody);

                //Request For Transaction Token Form Paytm API
                var jsonContent = new StringContent(JsonConvert.SerializeObject(requestBody), System.Text.Encoding.UTF8, "application/json");

                //FOR STAGING
                //  string url = $"https://securegw-stage.paytm.in/theia/api/v1/initiateTransaction?mid=";

                //For  Production 
                string url = _settingsReader.GetPaytmTransactionUrl().ToString();
                // --------PRODUCTION------------
                var response = await new HttpClient().PostAsync(url + _configuration.GetSection("PaytmCredentials:MerchantId").Value + "&orderId=" + orderId, jsonContent);
                
              //  var response = await new HttpClient().PostAsync(url + _configuration.GetSection("PaytmCredentials:STAGING_MerchantId").Value + "&orderId=" + orderId, jsonContent);
               var result = await response.Content.ReadAsStringAsync();

                TransactionPaytmResponseBody paytmResponseBody = JsonConvert.DeserializeObject<TransactionPaytmResponseBody>(result);

                 if(paytmResponseBody != null  && paytmResponseBody.Body.ResultInfo.ResultMsg.Equals("Success"))
                {
                    PaytmTransactionDetailsMobileApp paytmTransaction = new PaytmTransactionDetailsMobileApp
                    {
                        AccountNumber = userID,
                        Amount = Convert.ToDecimal(amount),
                        TxnToken = paytmResponseBody.Body.TxnToken,
                        UserName = paymentTransactionDTO.UserName,
                        TransactionDate = DateTime.Now,
                        Orderid = orderId,
                        Status = "INITIATED",
                        EmailId = paymentTransactionDTO.EmailId,
                        MobileNumber = paymentTransactionDTO.MobileNumber,
                        Signature = paytmResponseBody.Head.Signature,
                        PaymentGateway = gateway
                    };

                    bool rowAffected = await SavePaymentClientDetailsTODB(paytmTransaction);
                    if (rowAffected)
                    {
                        transactionToken = paytmResponseBody.Body.TxnToken;
                    }
                    else
                    {
                        throw new InvalidOperationException("Token Generated Successfully but Error saving the data into Database");
                    }
                }
                else
                {
                    throw new TransactionFailException($"Transaction Failed : report --{result} ");
                }

                return new { txnToken = transactionToken, orderIdQr = orderId };
            }catch(SqlException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw;
            }          
        }

        private string ValidateAmount(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Amount cannot be less than 0 or null");
            }

            return amount.ToString("0.00");
        }

        private async Task<bool> SavePaymentClientDetailsTODB(PaytmTransactionDetailsMobileApp paymentTransaction)
        {
            try
            {
                _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps.Add(paymentTransaction);

                int result = await _symBiosBroadbandBillsNotifier.SaveChangesAsync();

                if (result > 0)
                {
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw;
            }
            return false;
        }

        public async Task<PaytmValidateTransactionResponseBody> TransactionStatus(string orderId)
        {
            //-----PRODUCTION-----------
            string transactionStatusUrl = _settingsReader.GetPaytmTransactionStatusUrl().ToString();

            //For  Staging
           // string transactionStatusUrl = "https://securegw-stage.paytm.in/v3/order/status";


            try
            {
                Dictionary<string, string> body = new Dictionary<string, string>();
                Dictionary<string, string> head = new Dictionary<string, string>();
                Dictionary<string, Dictionary<string, string>> requestBody = new Dictionary<string, Dictionary<string, string>>();

                //------PROUCTION----------
                body.Add("mid", _configuration.GetSection("PaytmCredentials:MerchantId").Value); 

                //-------STAGING-------------
              //  body.Add("mid", _configuration.GetSection("PaytmCredentials:STAGING_MerchantId").Value);

                body.Add("orderId", orderId);


                //------PRODUCTION----------
                string paytmChecksum = Checksum.generateSignature(JsonConvert.SerializeObject(body), _configuration.GetSection("PaytmCredentials:MerchantKey").Value);


                //------STAGING----------
             //   string paytmChecksum = Checksum.generateSignature(JsonConvert.SerializeObject(body), _configuration.GetSection("PaytmCredentials:STAGING_MerchantKey").Value);

                head.Add("signature", paytmChecksum);

                requestBody.Add("body", body);
                requestBody.Add("head",head);

                var jsonContent = new StringContent(JsonConvert.SerializeObject(requestBody), System.Text.Encoding.UTF8, "application/json");


                var response = await new HttpClient().PostAsync( transactionStatusUrl,jsonContent);
                var result = await response.Content.ReadAsStringAsync();

                PaytmValidateTransactionResponseBody transactionResponseBody = JsonConvert.DeserializeObject<PaytmValidateTransactionResponseBody>(result);

                PaytmMobileAppLog paytmMobileAppLog = new PaytmMobileAppLog
                {
                    TimeStamp = DateTime.Now,
                    MessageTemplate = $" Transaction status for {orderId}",
                    Message = $"Transaction status from paytm is {transactionResponseBody.Body.ResultInfo.ResultStatus}",
                    Identifier = orderId
                };
                await SaveTransactionLocally(paytmMobileAppLog);

                return transactionResponseBody;

            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<PaytmPaymentResponse> UpdatePaytmTransaction(PaytmValidateTransactionResponseBody paytmResponse, string BanktxnId, PaytmResponse paytmResBody,string branchId)
        {
            string message = string.Empty;
            bool isPaymentSuccess = false;
            string locations = "DMP,KOH,MKG";
            try
            {

                PaytmTransactionDetailsMobileApp paytmTransaction = await _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps.FirstOrDefaultAsync(x => x.Orderid.Equals(paytmResponse.Body.OrderId));


                if (paytmTransaction == null)
                {
                    throw new DataNotFoundException("No ORDERID found for " + paytmResponse.Body.OrderId);
                }

                isPaymentSuccess = paytmResponse.Body.ResultInfo.ResultStatus.Equals("TXN_SUCCESS") ? true : false;

                string paymentStatus = string.Empty;

                if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_SUCCESS")
                {
                    paymentStatus = "SUCCESSFUL";
                }
                else if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_FAILURE")
                {
                    paymentStatus = "FAILURE";
                }
                else if (paytmResponse.Body.ResultInfo.ResultCode.Equals("810") || paytmResponse.Body.ResultInfo.ResultCode.Equals("402"))
                {
                    paymentStatus = "CANCELLED";
                }
                else
                {
                    paymentStatus = paytmResponse.Body.ResultInfo.ResultStatus.ToUpperInvariant();
                }


                paytmTransaction.Status = paymentStatus;                
                paytmTransaction.TxnToken = paytmResponse.Body.TxnId;
                paytmTransaction.BankTxnid = BanktxnId;
                paytmTransaction.PaymentMode = paytmResponse.Body.PaymentMode;
                paytmTransaction.Remarks = paytmResBody.RESPMSG;
                paytmTransaction.ResultCode = paytmResponse.Body.ResultInfo.ResultCode;
                paytmTransaction.RefundAmount = Convert.ToDecimal(paytmResponse.Body.RefundAmt);

                int result = await _symBiosBroadbandBillsNotifier.SaveChangesAsync();

                //int result = 0;

                if (result >0)
                {
                    message = "Trasaction Updated Successfully";
                }
                else
                {
                    message = "Transaction Update Failed";
                }

                PaytmMobileAppLog paytmMobileAppLog = new PaytmMobileAppLog
                {
                    TimeStamp = DateTime.Now,
                    MessageTemplate = $"Transaction status update locally for userid {paytmTransaction.AccountNumber}",
                    Message = message + " rowAffected : "+result + "   is payment succss : "+isPaymentSuccess,
                    Identifier = paytmResponse.Body.OrderId
                };
                await SaveTransactionLocally(paytmMobileAppLog);

                PaytmPaymentResponse paytmPayment = new PaytmPaymentResponse();

                string newStatus = CheckPaymentStatus(paytmResponse.Body.ResultInfo.ResultStatus);

                paytmPayment.Status = newStatus;

                paytmPayment.TrasactionDate = paytmResponse.Body.TxnDate;

                paytmPayment.UserId = paytmTransaction.AccountNumber;

                paytmPayment.TransactionId = paytmResponse.Body.TxnId;

                paytmPayment.UserName = paytmTransaction.UserName;

                paytmPayment.Amount = Convert.ToDouble(paytmResponse.Body.TxnAmount);

                paytmPayment.PaymentMode = paytmResBody.PAYMENTMODE;

               
                if (isPaymentSuccess)
                    {
                    BillPaymentRecieptDTO billPaymentRecieptDTO = null;

                
                    if (locations.Contains(branchId))
                    {
                        billPaymentRecieptDTO = await _billpayment.AddNewReceipt(paytmResponse, paytmTransaction);

                        if (billPaymentRecieptDTO.isAutoActivated)
                        {
                            paytmPayment.isAccountReactivated = billPaymentRecieptDTO.isAutoActivated;
                        }
                    }
                    else
                    {
                      billPaymentRecieptDTO = await _billpayment.AddNewReceiptMulti(paytmResponse, paytmTransaction,branchId);

                        if (billPaymentRecieptDTO.isAutoActivated)
                        {
                            paytmPayment.isAccountReactivated = billPaymentRecieptDTO.isAutoActivated;
                        }
                    }

                    if (billPaymentRecieptDTO != null)
                    {
                        if (billPaymentRecieptDTO.isRecieptAdded)
                        {
                            var totalBalance = await _applicationDbContext.Subscriberledgers.Where(um => um.Userid.Equals(paytmTransaction.AccountNumber))
                          .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr);

                            if (totalBalance != null)
                            {
                                paytmPayment.OutstandingAmount = Convert.ToDouble(totalBalance);
                            }

                            if (!string.IsNullOrEmpty(paytmTransaction.MobileNumber))
                            {
                                StringBuilder stringBuilder = new StringBuilder();

                                if(paytmTransaction.MobileNumber.Length < 11)
                                {
                                    paytmTransaction.MobileNumber = "91" + paytmTransaction.MobileNumber;
                                }


                                Log.Information("SMS URL : " + _settingsReader.GetPaymentSuccessSMS());

                                stringBuilder.Append(_settingsReader.GetPaymentSuccessSMS()).Replace("@AMOUNT", paytmResponse.Body.TxnAmount).Replace("@ACCOUNTID", paytmTransaction.AccountNumber).Replace("@PAYMENTTIME", paytmResponse.Body.TxnDate);

                                await _messagingUtility.SendSMS(stringBuilder.ToString(), paytmTransaction.MobileNumber);

                            }

                            if (!string.IsNullOrEmpty(paytmTransaction.EmailId))
                            {
                                string emailTemplate = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "emailtemplate_payment.htm");
                                string emailBody = await File.ReadAllTextAsync(emailTemplate);

                                StringBuilder body = new StringBuilder();

                                body.Append(emailBody.Replace("@NAME", paytmTransaction.UserName).Replace("@AMOUNT", paytmResponse.Body.TxnAmount).Replace("@ACCOUNTID",paytmTransaction.AccountNumber).Replace("@ORDERID", paytmResponse.Body.OrderId).Replace("@PAYMENTTIME", paytmResponse.Body.TxnDate));

                                string subject = "Payment recieved for User Id : "+paytmTransaction.AccountNumber;

                                await _messagingUtility.SendPrimaryEmail(paytmTransaction.EmailId, body.ToString(), subject);
                            }

                        }

                    }                
                   
                }
                return paytmPayment;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task SaveTransactionLocally(PaytmMobileAppLog paytmMobileAppLog)
        {
            try
            {
              //  Log.Information("INSIDE SVAE TRANSACTION LOCALLY");
                 _symBiosBroadbandBillsNotifier.PaytmMobileAppLogs.Add(paytmMobileAppLog);
                await _symBiosBroadbandBillsNotifier.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

        private string CheckPaymentStatus(string paymentStatus)
        {

            switch (paymentStatus)
            {
                case "PENDING":
                   return "Payment Pending";
                case "TXN_FAILURE":
                   return "Payment Failed";
                case "TXN_SUCCESS":
                    return "Payment Successful";
                default:
                   return "Payment Failed";
                
            }
        }

        public async Task<BillPaymentDetailsDTO> GetBillPaymentDetails(string userId)
        {
            try
            {
              
                var billPayment = await _applicationDbContext.Billdetails.Where(bd => bd.Userid.Equals(userId))
                    .OrderByDescending(bd=>bd.Billdate)
                    .Join(_applicationDbContext.Usermasters,
                          billdetails => billdetails.Userid,
                          usermaster => usermaster.Userid,
                          (billdetails, usermaster) => new BillPaymentDetailsDTO
                          {
                              BillDate = billdetails.Billdate,
                              BillNumber = billdetails.Billnumber,
                              Username = usermaster.Username,
                              Email = usermaster.Emailid,
                              Mobile = usermaster.Mobilenumber
                              
                          }).FirstOrDefaultAsync();

                var totalBalance = await _applicationDbContext.Subscriberledgers.Where(um => um.Userid.Equals(userId))
                               .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr);

                if (billPayment != null && totalBalance != null)
                {
                    billPayment.OutstandingAmount = Convert.ToDouble(totalBalance);
                }
                else
                {
                    throw new DataNotFoundException("No Bill Payments found");
                }

                billPayment.enablePayment = _settingsReader.GetPaymentEnable().ToString().Equals("true") ? true : false; 


                return billPayment;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<BillPaymentRecieptDTO> verifyTransactions(string userId,string branchId)
        {
            BillPaymentRecieptDTO billPaymentReciept = null;
            try
            {

                DateTime firstDateOfCurrentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                List<PaytmTransactionDetailsMobileApp> transactions = await _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps
                    .Where(sb=>((sb.TransactionDate >= firstDateOfCurrentMonth && sb.Status.Equals("INITIATED")) || sb.RefundAmount > 0) && sb.AccountNumber.Equals(userId)).ToListAsync();

                if (transactions.Count > 0)
                {
                    foreach (var transaction in transactions)
                    {
                        var paytmResponse = await TransactionStatus(transaction.Orderid);
                        PaytmTransactionDetailsMobileApp paytmTransaction = await _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps.FirstOrDefaultAsync(x => x.Orderid.Equals(paytmResponse.Body.OrderId));


                        if (paytmTransaction == null)
                        {
                            throw new DataNotFoundException("No ORDERID found for " + paytmResponse.Body.OrderId);
                        }

                        string paymentStatus = string.Empty;

                        if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_SUCCESS")
                        {
                            paymentStatus = "SUCCESSFUL";
                        }
                        else if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_FAILURE")
                        {
                            paymentStatus = "FAILURE";
                        }
                        else if (paytmResponse.Body.ResultInfo.ResultCode.Equals("810") || paytmResponse.Body.ResultInfo.ResultCode.Equals("402"))
                        {
                            paymentStatus = "CANCELLED";
                        }
                        else
                        {
                            paymentStatus = paytmResponse.Body.ResultInfo.ResultStatus.ToUpperInvariant();
                        }


                        paytmTransaction.Status = paymentStatus;
                        paytmTransaction.TxnToken = paytmResponse.Body.TxnId;
                        paytmTransaction.PaymentMode = paytmResponse.Body.PaymentMode;
                        paytmTransaction.Remarks = paytmResponse.Body.ResultInfo.ResultMsg;
                        paytmTransaction.ResultCode = paytmResponse.Body.ResultInfo.ResultCode;
                        paytmTransaction.RefundAmount = Convert.ToDecimal(paytmResponse.Body.RefundAmt);

                        await _symBiosBroadbandBillsNotifier.SaveChangesAsync();

                        if (paymentStatus.Equals("SUCCESSFUL"))
                        {
                            if(branchId.Contains("DMP") || branchId.Contains("KOH") || branchId.Contains("MKG"))
                            {
                                billPaymentReciept = await _billpayment.AddNewReceipt(paytmResponse, paytmTransaction);

                            }
                            else
                            {
                                billPaymentReciept = await _billpayment.AddNewReceiptMulti(paytmResponse, paytmTransaction, branchId);

                            }
                        }
                    }
                }

                return billPaymentReciept;

             }catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<TransactionUpdateResponse> verifyTransactionsDynamicQR(List<string> userId, string branchId, string username, string password)
        {
            List<BillPaymentRecieptDTO> billPaymentRecieptList = new List<BillPaymentRecieptDTO>();

            TransactionUpdateResponse transactionUpdate = new TransactionUpdateResponse();

            BillPaymentRecieptDTO billPaymentReciept = new BillPaymentRecieptDTO();
            try
            {

                var hashedPassword = Encryption.Encrypt(password, 20);

                var isValid = await _multiContext.Systemusermasters.Where(s=>s.Empid.Equals("developer") && s.Password.Equals(hashedPassword)).FirstOrDefaultAsync();

                if(isValid == null)
                {
                    throw new InvalidCredentialsException("Not Authorized");
                }

                DateTime firstDateOfCurrentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                List<MailQueueArchive> transactions = await _symBiosBroadbandBillsNotifier.MailQueueArchives
                    .Where(sb => sb.Qrorderid !=null && userId.Contains(sb.Userid)).ToListAsync();



                if (transactions.Count > 0)
                {
                    foreach (var transaction in transactions)
                    {

                        Onlineqrpaymentclientdetail onlineqrpaymentclientdetail = await _symBiosBroadbandBillsNotifier.Onlineqrpaymentclientdetails
                       .Where(qr => qr.AccountNumber.Equals(transaction.Userid) && transaction.Qrorderid.Equals(qr.Qrorderid)).FirstOrDefaultAsync();


                        if(onlineqrpaymentclientdetail == null)
                        {
                        var paytmResponse = await TransactionStatus(transaction.Qrorderid);

                        string paymentStatus = string.Empty;

                        if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_SUCCESS")
                        {
                            paymentStatus = "SUCCESSFUL";
                        }
                        else if (paytmResponse.Body.ResultInfo.ResultStatus == "TXN_FAILURE")
                        {
                            paymentStatus = "FAILURE";
                        }
                        else if (paytmResponse.Body.ResultInfo.ResultCode.Equals("810") || paytmResponse.Body.ResultInfo.ResultCode.Equals("402"))
                        {
                            paymentStatus = "CANCELLED";
                        }
                        else
                        {
                            paymentStatus = paytmResponse.Body.ResultInfo.ResultStatus.ToUpperInvariant();
                        }

                        if (paymentStatus.Equals("SUCCESSFUL"))
                        {
                            if (branchId.Contains("DMP") || branchId.Contains("KOH") || branchId.Contains("MKG"))
                            {
                                billPaymentReciept = await _billpayment.AddNewQRPaymentReceipt(paytmResponse, transaction.Userid);

                            }
                            else
                            {
                                billPaymentReciept = await _billpayment.AddNewwQRPaymentReceiptMulti(paytmResponse, transaction.Userid, branchId);

                            }

                            billPaymentRecieptList.Add(billPaymentReciept);
                        }
                    }

                    }
                }

                transactionUpdate.billPaymentReciepts = billPaymentRecieptList;


                if (billPaymentRecieptList.Any())
                {
                    transactionUpdate.message = "Payments Updated Successfully";
                }
                else
                {
                    transactionUpdate.message = "Payment is Up to Date";
                }



                return transactionUpdate;

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                throw ex;
            }
        }

        public async Task<List<PaytmTransactionDetailsDTO>> GetLast6MonthsTransactions(string userId, string status, bool verify,string branchId)
        {
            try
            {
                if (verify)
                {
                  BillPaymentRecieptDTO billPaymentReciept =  await verifyTransactions(userId, branchId);
                }        

                DateTime lastSixMonthDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-6);

                if (status.Equals("ALL")){
                    var last6MonthsTransactions = await _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps
                       .OrderByDescending(sb => sb.TransactionDate)
                       .Where(sb => sb.TransactionDate > lastSixMonthDate && sb.AccountNumber.Equals(userId))
                       .Select(sb => new PaytmTransactionDetailsDTO
                       {
                           AccountNumber = sb.AccountNumber,
                           UserName = sb.UserName,
                           TransactionDate = sb.TransactionDate,
                           Orderid = sb.Orderid,
                           Status = sb.Status,
                           Amount = sb.Amount,
                           PaymentMode = sb.PaymentMode,
                           BankTxnid = sb.BankTxnid,
                           RefundAmount = sb.RefundAmount,
                           RefundMessage = sb.RefundAmount > 0 ? "Your refund is currently being processed" : "N/A"
                       }).ToListAsync();

                    return last6MonthsTransactions;
                }
                else {

                    var last6MonthsTransactions = await _symBiosBroadbandBillsNotifier.PaytmTransactionDetailsMobileApps
                        .OrderByDescending(sb => sb.TransactionDate)
                        .Where(sb => sb.TransactionDate > lastSixMonthDate && sb.AccountNumber.Equals(userId) && sb.Status.Equals(status.ToUpperInvariant()))
                        .Select(sb => new PaytmTransactionDetailsDTO
                        {
                            AccountNumber = sb.AccountNumber,
                            UserName = sb.UserName,
                            TransactionDate = sb.TransactionDate,
                            Orderid = sb.Orderid,
                            Status = sb.Status,
                            Amount = sb.Amount,
                            PaymentMode = sb.PaymentMode,
                            BankTxnid = sb.BankTxnid,
                            RefundAmount = sb.RefundAmount,
                            RefundMessage = sb.RefundAmount > 0 ? "Your refund is currently being processed" : "N/A"
                        }).ToListAsync();

                    return last6MonthsTransactions;
                }

            } catch (Exception ex) {
                throw;
            }
        }

    }
}

