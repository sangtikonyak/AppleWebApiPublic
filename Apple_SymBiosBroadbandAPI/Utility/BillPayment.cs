using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;

namespace SymBiosBroadbandAPI2.Utility

{
    public class BillPayment
    {

        private readonly ApplicationDBContext _applicationDbContext;

        private readonly Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext _MULTILOCATIONSContext;

        private IUnitOfWork unitOfWork;

        private readonly TwentyFourOnlineService twentyFourOnlineService;
        public BillPayment(ApplicationDBContext applicationDBContext, Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext MULTILOCATIONSContext,IUnitOfWork unitOfWork, TwentyFourOnlineService twentyFourOnlineService = null)
        {

            _applicationDbContext = applicationDBContext;
            _MULTILOCATIONSContext = MULTILOCATIONSContext;
            this.unitOfWork = unitOfWork;
            this.twentyFourOnlineService = twentyFourOnlineService;
        }

        public async Task<BillPaymentRecieptDTO> AddNewReceipt(PaytmValidateTransactionResponseBody paytmResponse, PaytmTransactionDetailsMobileApp paytmTransaction)
        {

            try
            {

                BillPaymentRecieptDTO paymentRecieptDTO = new BillPaymentRecieptDTO();  

               await unitOfWork.BeginTransactionAsync();

               // string strNewReceiptID = string.Empty;
                 string strNewReceiptID = "RCX-";

               

                string receiptDetailInsertQuery = "INSERT INTO RECEIPTDETAILS (userid,receiptid,receiptnumber, amount, INSTRUMENT,remarks,paymentdate,modon) VALUES (@userid,@receiptid,@receiptnumber, @amount,@INSTRUMENT,@remarks,@paymentdate,@modon)";

                string subscriberLedgerQuery = "INSERT INTO SUBSCRIBERLEDGER (userid,specifications,cr,dr,instrumentid,modon) VALUES (@userid,@specifications,@cr,@dr,@instrumentid,@modon)";

                Receiptdetail receiptdetailFromDB = await _applicationDbContext.Receiptdetails.Where(rd => rd.Receiptnumber.Equals(paytmResponse.Body.OrderId)).FirstOrDefaultAsync();

                //if (receiptdetailFromDB == null)
                //{
                //    string maxReceiptId = _applicationDbContext.Receiptdetails.Select(r => new{
                //                          ReceiptNumber = Convert.ToInt32(r.Receiptid.Substring(4, 6))})
                //                         .Max(x => x.ReceiptNumber + 1).ToString();

                //    // strNewReceiptID = branchId.Contains(locations) ? "RCX-1" : branchId + "-RCT";

                //    if (string.IsNullOrEmpty(maxReceiptId))
                //    {
                //        strNewReceiptID += "100001";

                //    }
                //    else
                //    {
                //        strNewReceiptID += maxReceiptId;
                //    }

                //    await _applicationDbContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
                //        new SqlParameter("@userid", paytmTransaction.AccountNumber),
                //        new SqlParameter("@receiptid", strNewReceiptID),
                //        new SqlParameter("@receiptnumber", paytmResponse.Body.OrderId),
                //        new SqlParameter("@amount", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                //        new SqlParameter("@INSTRUMENT", "ONLINEPAY"),
                //        new SqlParameter("@remarks", "MOBILE-APP"),
                //        new SqlParameter("@paymentdate", paytmResponse.Body.TxnDate),
                //        new SqlParameter("@modon", DateTime.Now));

                //    await _applicationDbContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
                //         new SqlParameter("@userid", paytmTransaction.AccountNumber),
                //         new SqlParameter("@specifications", $"Payment Received: Receipt No:  {paytmResponse.Body.OrderId}"),
                //         new SqlParameter("@cr", "0"),
                //         new SqlParameter("@dr", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                //         new SqlParameter("@instrumentid", strNewReceiptID),
                //         new SqlParameter("@modon", DateTime.Now));

                //    await unitOfWork.CommitTransactionAsync();
                //    await unitOfWork.SaveChangesAsync();


                //    var validStatuses = new[] { "N", "P","T" };

                //    UserStatusInfo userData = await _applicationDbContext.Usermasters.Where((userMaster) => userMaster.Userid.Equals(paytmTransaction.AccountNumber) && validStatuses.Contains(userMaster.Status))
                //                             .Join(_applicationDbContext.Userbillinginfos,
                //                              um => um.Userid,
                //                              ub => ub.Userid,
                //                             (um, ub) => new
                //                             {um, ub})
                //                            .Join(_applicationDbContext.Billplans,
                //                             combined => combined.ub.Billplanid,
                //                             bp => bp.Billplanid,
                //                             (combined, bp) => new UserStatusInfo
                //                             {
                //                              Username = combined.um.Username,
                //                              Mrate = Convert.ToDecimal(bp.Mrate)
                //                              }).FirstOrDefaultAsync();



                //    if (userData != null)
                //    {
                //        Usermaster usermaster = await _applicationDbContext.Usermasters.Where((um) => um.Userid.Equals(paytmTransaction.AccountNumber) && validStatuses.Contains(um.Status)).FirstOrDefaultAsync();

                //        if (usermaster != null)
                //        {

                //            string userStatusQuery = "insert into USERSTATUSLOG(USERID, DATE, REMARKS, STATUS, MODBY) values(@userid, @Idate, @REMARKS, @STATUS, @MODBY)";

                //            var totalBalance = await _applicationDbContext.Subscriberledgers.Where(um => um.Userid.Equals(paytmTransaction.AccountNumber))
                //                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                //            if (totalBalance != null && totalBalance < userData.Mrate)
                //            {
                //                bool isAutoActivated = await twentyFourOnlineService.AccountReactivation(userData.Username, "Active");

                //                if (isAutoActivated)
                //                {
                //                    await _applicationDbContext.Database.ExecuteSqlRawAsync(userStatusQuery,
                //                  new SqlParameter("@userid", usermaster.Userid),
                //                  new SqlParameter("@Idate", paytmResponse.Body.TxnDate),
                //                  new SqlParameter("@REMARKS", "Auto Reactivated"),
                //                  new SqlParameter("@STATUS", "A"),
                //                  new SqlParameter("@MODBY", "Auto"));

                //                    await _applicationDbContext.Database.ExecuteSqlRawAsync("update usermaster set status = @status where userid = @userid",
                //                        new SqlParameter("@status", "A"),
                //                        new SqlParameter("@userid", usermaster.Userid));
                //                }
                //                paymentRecieptDTO.isAutoActivated = isAutoActivated;
                //            }
                //            else
                //            {
                //                paymentRecieptDTO.isAutoActivated = false;
                //            }

                //        }
                //    }

                //}

                if (receiptdetailFromDB == null)
                {
                    int newReceiptNumber = 100001;

                    var receiptNumbers = await _applicationDbContext.Receiptdetails
                        .Where(r => r.Receiptid.Length >= 10)
                        .Select(r => Convert.ToInt32(r.Receiptid.Substring(4, 6)))
                        .ToListAsync();

                    if (receiptNumbers.Any())
                    {
                        newReceiptNumber = receiptNumbers.Max() + 1;
                    }

                    strNewReceiptID += newReceiptNumber.ToString();

                    await _applicationDbContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
                        new SqlParameter("@userid", paytmTransaction.AccountNumber),
                        new SqlParameter("@receiptid", strNewReceiptID),
                        new SqlParameter("@receiptnumber", paytmResponse.Body.OrderId),
                        new SqlParameter("@amount", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                        new SqlParameter("@INSTRUMENT", "ONLINEPAY"),
                        new SqlParameter("@remarks", "MOBILE-APP"),
                        new SqlParameter("@paymentdate", paytmResponse.Body.TxnDate),
                        new SqlParameter("@modon", DateTime.Now));

                    await _applicationDbContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
                        new SqlParameter("@userid", paytmTransaction.AccountNumber),
                        new SqlParameter("@specifications", $"Payment Received: Receipt No:  {paytmResponse.Body.OrderId}"),
                        new SqlParameter("@cr", "0"),
                        new SqlParameter("@dr", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                        new SqlParameter("@instrumentid", strNewReceiptID),
                        new SqlParameter("@modon", DateTime.Now));

                    await unitOfWork.CommitTransactionAsync();
                    await unitOfWork.SaveChangesAsync();


                    var validStatuses = new[] { "N", "P", "T" };

                    var userData = await _applicationDbContext.Usermasters
                        .Where(um => um.Userid.Equals(paytmTransaction.AccountNumber) && validStatuses.Contains(um.Status))
                        .Join(_applicationDbContext.Userbillinginfos,
                            um => um.Userid,
                            ub => ub.Userid,
                            (um, ub) => new { um, ub })
                        .Join(_applicationDbContext.Billplans,
                            combined => combined.ub.Billplanid,
                            bp => bp.Billplanid,
                            (combined, bp) => new UserStatusInfo
                            {
                                Username = combined.um.Username,
                                Mrate = Convert.ToDecimal(bp.Mrate)
                            })
                        .FirstOrDefaultAsync();

                    if (userData != null)
                    {
                        var usermaster = await _applicationDbContext.Usermasters
                            .Where(um => um.Userid.Equals(paytmTransaction.AccountNumber) && validStatuses.Contains(um.Status))
                            .FirstOrDefaultAsync();

                        if (usermaster != null)
                        {
                            string userStatusQuery = "insert into USERSTATUSLOG(USERID, DATE, REMARKS, STATUS, MODBY) values(@userid, @Idate, @REMARKS, @STATUS, @MODBY)";

                            var totalBalance = await _applicationDbContext.Subscriberledgers
                                .Where(um => um.Userid.Equals(paytmTransaction.AccountNumber))
                                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                            if (totalBalance < userData.Mrate)
                            {
                                bool isAutoActivated = await twentyFourOnlineService.AccountReactivation(userData.Username, "Active");

                                if (isAutoActivated)
                                {
                                    await _applicationDbContext.Database.ExecuteSqlRawAsync(userStatusQuery,
                                        new SqlParameter("@userid", usermaster.Userid),
                                        new SqlParameter("@Idate", paytmResponse.Body.TxnDate),
                                        new SqlParameter("@REMARKS", "Auto Reactivated"),
                                        new SqlParameter("@STATUS", "A"),
                                        new SqlParameter("@MODBY", "Auto"));

                                    await _applicationDbContext.Database.ExecuteSqlRawAsync(
                                        "update usermaster set status = @status where userid = @userid",
                                        new SqlParameter("@status", "A"),
                                        new SqlParameter("@userid", usermaster.Userid));
                                }
                                paymentRecieptDTO.isAutoActivated = isAutoActivated;
                            }
                            else
                            {
                                paymentRecieptDTO.isAutoActivated = false;
                            }
                        }
                    }
                }


                paymentRecieptDTO.isRecieptAdded = true;
                paymentRecieptDTO.message = "Recipet added successfully";

                Log.Information("Payment Receipt : " + JsonConvert.SerializeObject(paymentRecieptDTO));

                return paymentRecieptDTO;

            }
            catch (Exception ex)
            {
                await unitOfWork.RollBackAsync();
                Log.Information("PAYMENTRECEIPTISSUE:" + JsonConvert.SerializeObject(ex));
                return null;
            }
        }


        public async Task<BillPaymentRecieptDTO> AddNewReceiptMulti(PaytmValidateTransactionResponseBody paytmResponse, PaytmTransactionDetailsMobileApp paytmTransaction,string branchId)
        {

            try
            {
                unitOfWork.SetContextToMultiLocations();

                BillPaymentRecieptDTO paymentRecieptDTO = new BillPaymentRecieptDTO();

                await unitOfWork.BeginTransactionAsync();
                string strNewReceiptID = string.Empty;

                string receiptDetailInsertQuery = "INSERT INTO RECEIPTDETAILS (userid,ENTRYreceiptid,TRANSACTIONRECEIPTID, amount, INSTRUMENT,remarks,paymentdate,modon) VALUES (@userid,@ENTRYreceiptid,@TRANSACTIONRECEIPTID, @amount,@INSTRUMENT,@remarks,@paymentdate,@modon)";

                string subscriberLedgerQuery = "INSERT INTO SUBSCRIBERLEDGER (userid,specifications,cr,dr,instrumentid,modon) VALUES (@userid,@specifications,@cr,@dr,@instrumentid,@modon)";

               Models.MULTModel.APPLE_MULTILOCATIONS.Receiptdetail receiptdetailFromDB = await _MULTILOCATIONSContext.Receiptdetails.Where(rd => rd.Transactionreceiptid.Equals(paytmResponse.Body.OrderId)).FirstOrDefaultAsync();

                if (receiptdetailFromDB == null)
                {
                    string maxReceiptId = _MULTILOCATIONSContext.Receiptdetails.Where(rd=>rd.Entryreceiptid.StartsWith(branchId))
                        .Select(r => new {
                        ReceiptNumber = Convert.ToInt32(r.Entryreceiptid.Substring(9, 6))})
                                         .Max(x => x.ReceiptNumber + 1).ToString();

                    // strNewReceiptID = branchId.Contains(locations) ? "RCX-1" : branchId + "-RCT";

                    if (string.IsNullOrEmpty(maxReceiptId))
                    {
                        strNewReceiptID += "100001";

                    }
                    else
                    {
                        strNewReceiptID = branchId + "-RCT"+maxReceiptId;
                    }

                    UserStatusInfo userData = await _MULTILOCATIONSContext.Usermasters.Where((userMaster) => userMaster.Userid.Equals(paytmTransaction.AccountNumber) && userMaster.Status.Equals("N"))
                     .Join(_MULTILOCATIONSContext.Userbillinginfos,
                       um => um.Userid,
                       ub => ub.Userid,
                     (um, ub) => new
                     {
                         um,
                         ub
                     })
                   .Join(_MULTILOCATIONSContext.Billplans,
                   combined => combined.ub.Billplanid,
                   bp => bp.Billplanid,
                   (combined, bp) => new UserStatusInfo
                   {
                       Username = combined.um.Username,
                       Mrate = Convert.ToDecimal(bp.Mrate)
                   }).FirstOrDefaultAsync();



                    if (userData != null)
                    {
                        Models.MULTModel.APPLE_MULTILOCATIONS.Usermaster usermaster = await _MULTILOCATIONSContext.Usermasters.Where((um) => um.Userid.Equals(paytmTransaction.AccountNumber) && um.Status.Equals("N")).FirstOrDefaultAsync();

                        if (usermaster != null)
                        {

                            string userStatusQuery = "insert into USERSTATUSLOG(USERID, DATE, REMARKS, STATUS, MODBY) values(@userid, @Idate, @REMARKS, @STATUS, @MODBY)";

                            var totalBalance = await _MULTILOCATIONSContext.Subscriberledgers.Where(um => um.Userid.Equals(paytmTransaction.AccountNumber))
                                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                            if (totalBalance != null && totalBalance < userData.Mrate)
                            {


                                bool isAutoActivated = await twentyFourOnlineService.AccountReactivation(userData.Username, "Active");

                                if (isAutoActivated)
                                {
                                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(userStatusQuery,
                                  new SqlParameter("@userid", usermaster.Userid),
                                  new SqlParameter("@Idate", paytmResponse.Body.TxnDate),
                                  new SqlParameter("@REMARKS", "Auto Reactivated"),
                                  new SqlParameter("@STATUS", "A"),
                                  new SqlParameter("@MODBY", "Auto"));

                                    usermaster.Status = "A";
                                }
                                paymentRecieptDTO.isAutoActivated = isAutoActivated;
                            }
                            else
                            {
                                paymentRecieptDTO.isAutoActivated = false;
                            }

                        }
                    }

                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
                        new SqlParameter("@userid", paytmTransaction.AccountNumber),
                        new SqlParameter("@ENTRYreceiptid", strNewReceiptID),
                        new SqlParameter("@TRANSACTIONRECEIPTID", paytmResponse.Body.OrderId),
                        new SqlParameter("@amount", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                        new SqlParameter("@INSTRUMENT", "ONLINEPAY"),
                        new SqlParameter("@remarks", "MOBILE-APP"),
                        new SqlParameter("@paymentdate", paytmResponse.Body.TxnDate),
                        new SqlParameter("@modon", DateTime.Now));

                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
                         new SqlParameter("@userid", paytmTransaction.AccountNumber),
                         new SqlParameter("@specifications", $"Payment Received: Order Id:  {paytmResponse.Body.OrderId}"),
                         new SqlParameter("@cr", "0"),
                         new SqlParameter("@dr", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                         new SqlParameter("@instrumentid", strNewReceiptID),
                         new SqlParameter("@modon", DateTime.Now));
                }

                await unitOfWork.CommitTransactionAsync();
                await unitOfWork.SaveChangesAsync();

                paymentRecieptDTO.isRecieptAdded = true;

                return paymentRecieptDTO;

            }
            catch (Exception ex)
            {

                await unitOfWork.RollBackAsync();
                Log.Information("PAYMENTRECEIPTISSUE MULT:" + JsonConvert.SerializeObject(ex));
                return null;
            }
        }

        public async Task<BillPaymentRecieptDTO> AddNewQRPaymentReceipt(PaytmValidateTransactionResponseBody paytmResponse,string userid)
        {

            try
            {

                BillPaymentRecieptDTO paymentRecieptDTO = new BillPaymentRecieptDTO();

                await unitOfWork.BeginTransactionAsync();

                // string strNewReceiptID = string.Empty;
                string strNewReceiptID = "RCX-";



                string receiptDetailInsertQuery = "INSERT INTO RECEIPTDETAILS (userid,receiptid,receiptnumber, amount, INSTRUMENT,remarks,paymentdate,modon) VALUES (@userid,@receiptid,@receiptnumber, @amount,@INSTRUMENT,@remarks,@paymentdate,@modon)";

                string subscriberLedgerQuery = "INSERT INTO SUBSCRIBERLEDGER (userid,specifications,cr,dr,instrumentid,modon) VALUES (@userid,@specifications,@cr,@dr,@instrumentid,@modon)";

                Receiptdetail receiptdetailFromDB = await _applicationDbContext.Receiptdetails.Where(rd => rd.Receiptnumber.Equals(paytmResponse.Body.OrderId)).FirstOrDefaultAsync();

                if (receiptdetailFromDB == null)
                {
                    string maxReceiptId = _applicationDbContext.Receiptdetails.Select(r => new {
                        ReceiptNumber = Convert.ToInt32(r.Receiptid.Substring(4, 6))
                    })
                                         .Max(x => x.ReceiptNumber + 1).ToString();

                    // strNewReceiptID = branchId.Contains(locations) ? "RCX-1" : branchId + "-RCT";

                    if (string.IsNullOrEmpty(maxReceiptId))
                    {
                        strNewReceiptID += "100001";

                    }
                    else
                    {
                        strNewReceiptID += maxReceiptId;
                    }

                    UserStatusInfo userData = await _applicationDbContext.Usermasters.Where((userMaster) => userMaster.Userid.Equals(userid) && userMaster.Status.Equals("N"))
                    .Join(_applicationDbContext.Userbillinginfos,
                      um => um.Userid,
                      ub => ub.Userid,
                    (um, ub) => new
                    {
                        um,
                        ub
                    })
                  .Join(_applicationDbContext.Billplans,
                  combined => combined.ub.Billplanid,
                  bp => bp.Billplanid,
                  (combined, bp) => new UserStatusInfo
                  {
                      Username = combined.um.Username,
                      Mrate = Convert.ToDecimal(bp.Mrate)
                  }).FirstOrDefaultAsync();



                    if (userData != null)
                    {
                        Usermaster usermaster = await _applicationDbContext.Usermasters.Where((um) => um.Userid.Equals(userid) && um.Status.Equals("N")).FirstOrDefaultAsync();

                        if (usermaster != null)
                        {

                            string userStatusQuery = "insert into USERSTATUSLOG(USERID, DATE, REMARKS, STATUS, MODBY) values(@userid, @Idate, @REMARKS, @STATUS, @MODBY)";

                            var totalBalance = await _applicationDbContext.Subscriberledgers.Where(um => um.Userid.Equals(userid))
                                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                            if (totalBalance != null && totalBalance < userData.Mrate)
                            {


                                bool isAutoActivated = await twentyFourOnlineService.AccountReactivation(userData.Username, "Active");

                                if (isAutoActivated)
                                {
                                    await _applicationDbContext.Database.ExecuteSqlRawAsync(userStatusQuery,
                                  new SqlParameter("@userid", usermaster.Userid),
                                  new SqlParameter("@Idate", paytmResponse.Body.TxnDate),
                                  new SqlParameter("@REMARKS", "Auto Reactivated"),
                                  new SqlParameter("@STATUS", "A"),
                                  new SqlParameter("@MODBY", "Auto"));

                                    usermaster.Status = "A";
                                }
                                paymentRecieptDTO.isAutoActivated = isAutoActivated;
                            }
                            else
                            {
                                paymentRecieptDTO.isAutoActivated = false;
                            }

                        }
                    }

                    await _applicationDbContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
                        new SqlParameter("@userid",userid),
                        new SqlParameter("@receiptid", strNewReceiptID),
                        new SqlParameter("@receiptnumber", paytmResponse.Body.OrderId),
                        new SqlParameter("@amount", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                        new SqlParameter("@INSTRUMENT", "ONLINEPAY"),
                        new SqlParameter("@remarks", "MOBILE-APP"),
                        new SqlParameter("@paymentdate", paytmResponse.Body.TxnDate),
                        new SqlParameter("@modon", DateTime.Now));

                    await _applicationDbContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
                         new SqlParameter("@userid", userid),
                         new SqlParameter("@specifications", $"Payment Received: Receipt No:  {paytmResponse.Body.OrderId}"),
                         new SqlParameter("@cr", "0"),
                         new SqlParameter("@dr", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                         new SqlParameter("@instrumentid", strNewReceiptID),
                         new SqlParameter("@modon", DateTime.Now));

                    await unitOfWork.CommitTransactionAsync();
                    await unitOfWork.SaveChangesAsync();

                }


                paymentRecieptDTO.isRecieptAdded = true;
                 
                paymentRecieptDTO.userId = userid;

                return paymentRecieptDTO;

            }
            catch (Exception ex)
            {
                await unitOfWork.RollBackAsync();
                Log.Information("PAYMENTRECEIPTISSUE:" + JsonConvert.SerializeObject(ex));
                return null;
            }
        }


        public async Task<BillPaymentRecieptDTO> AddNewwQRPaymentReceiptMulti(PaytmValidateTransactionResponseBody paytmResponse, string userid, string branchId)
        {

            try
            {
                unitOfWork.SetContextToMultiLocations();

                BillPaymentRecieptDTO paymentRecieptDTO = new BillPaymentRecieptDTO();

                await unitOfWork.BeginTransactionAsync();
                string strNewReceiptID = string.Empty;

                string receiptDetailInsertQuery = "INSERT INTO RECEIPTDETAILS (userid,ENTRYreceiptid,TRANSACTIONRECEIPTID, amount, INSTRUMENT,remarks,paymentdate,modon) VALUES (@userid,@ENTRYreceiptid,@TRANSACTIONRECEIPTID, @amount,@INSTRUMENT,@remarks,@paymentdate,@modon)";

                string subscriberLedgerQuery = "INSERT INTO SUBSCRIBERLEDGER (userid,specifications,cr,dr,instrumentid,modon) VALUES (@userid,@specifications,@cr,@dr,@instrumentid,@modon)";

                Models.MULTModel.APPLE_MULTILOCATIONS.Receiptdetail receiptdetailFromDB = await _MULTILOCATIONSContext.Receiptdetails.Where(rd => rd.Transactionreceiptid.Equals(paytmResponse.Body.OrderId)).FirstOrDefaultAsync();

                if (receiptdetailFromDB == null)
                {
                    string maxReceiptId = _MULTILOCATIONSContext.Receiptdetails.Where(rd => rd.Entryreceiptid.StartsWith(branchId))
                        .Select(r => new {
                            ReceiptNumber = Convert.ToInt32(r.Entryreceiptid.Substring(9, 6))
                        })
                                         .Max(x => x.ReceiptNumber + 1).ToString();

                    // strNewReceiptID = branchId.Contains(locations) ? "RCX-1" : branchId + "-RCT";

                    if (string.IsNullOrEmpty(maxReceiptId))
                    {
                        strNewReceiptID += "100001";

                    }
                    else
                    {
                        strNewReceiptID = branchId + "-RCT" + maxReceiptId;
                    }

                    UserStatusInfo userData = await _MULTILOCATIONSContext.Usermasters.Where((userMaster) => userMaster.Userid.Equals(userid) && userMaster.Status.Equals("N"))
                     .Join(_MULTILOCATIONSContext.Userbillinginfos,
                       um => um.Userid,
                       ub => ub.Userid,
                     (um, ub) => new
                     {
                         um,
                         ub
                     })
                   .Join(_MULTILOCATIONSContext.Billplans,
                   combined => combined.ub.Billplanid,
                   bp => bp.Billplanid,
                   (combined, bp) => new UserStatusInfo
                   {
                       Username = combined.um.Username,
                       Mrate = Convert.ToDecimal(bp.Mrate)
                   }).FirstOrDefaultAsync();



                    if (userData != null)
                    {
                        Models.MULTModel.APPLE_MULTILOCATIONS.Usermaster usermaster = await _MULTILOCATIONSContext.Usermasters.Where((um) => um.Userid.Equals(userid) && um.Status.Equals("N")).FirstOrDefaultAsync();

                        if (usermaster != null)
                        {

                            string userStatusQuery = "insert into USERSTATUSLOG(USERID, DATE, REMARKS, STATUS, MODBY) values(@userid, @Idate, @REMARKS, @STATUS, @MODBY)";

                            var totalBalance = await _MULTILOCATIONSContext.Subscriberledgers.Where(um => um.Userid.Equals(userid))
                                .SumAsync(s => (decimal?)s.Cr - (decimal?)s.Dr) ?? 0m;

                            if (totalBalance != null && totalBalance < userData.Mrate)
                            {


                                bool isAutoActivated = await twentyFourOnlineService.AccountReactivation(userData.Username, "Active");

                                if (isAutoActivated)
                                {
                                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(userStatusQuery,
                                  new SqlParameter("@userid", usermaster.Userid),
                                  new SqlParameter("@Idate", paytmResponse.Body.TxnDate),
                                  new SqlParameter("@REMARKS", "Auto Reactivated"),
                                  new SqlParameter("@STATUS", "A"),
                                  new SqlParameter("@MODBY", "Auto"));

                                    usermaster.Status = "A";
                                }
                                paymentRecieptDTO.isAutoActivated = isAutoActivated;
                            }
                            else
                            {
                                paymentRecieptDTO.isAutoActivated = false;
                            }

                        }
                    }

                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
                        new SqlParameter("@userid", userid),
                        new SqlParameter("@ENTRYreceiptid", strNewReceiptID),
                        new SqlParameter("@TRANSACTIONRECEIPTID", paytmResponse.Body.OrderId),
                        new SqlParameter("@amount", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                        new SqlParameter("@INSTRUMENT", "ONLINEPAY"),
                        new SqlParameter("@remarks", "MOBILE-APP"),
                        new SqlParameter("@paymentdate", paytmResponse.Body.TxnDate),
                        new SqlParameter("@modon", DateTime.Now));

                    await _MULTILOCATIONSContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
                         new SqlParameter("@userid", userid),
                         new SqlParameter("@specifications", $"Payment Received: Order Id:  {paytmResponse.Body.OrderId}"),
                         new SqlParameter("@cr", "0"),
                         new SqlParameter("@dr", Convert.ToDouble(paytmResponse.Body.TxnAmount)),
                         new SqlParameter("@instrumentid", strNewReceiptID),
                         new SqlParameter("@modon", DateTime.Now));
                }

                await unitOfWork.CommitTransactionAsync();
                await unitOfWork.SaveChangesAsync();

                paymentRecieptDTO.isRecieptAdded = true;

                return paymentRecieptDTO;

            }
            catch (Exception ex)
            {

                await unitOfWork.RollBackAsync();
                Log.Information("PAYMENTRECEIPTISSUE MULT:" + JsonConvert.SerializeObject(ex));
                return null;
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
    }
}
