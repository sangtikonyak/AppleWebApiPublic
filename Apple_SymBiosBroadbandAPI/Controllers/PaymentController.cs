
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Paytm;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Jwt_Filter;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;
using SymBiosBroadbandAPI2.Repository;
using System;

namespace SymBiosBroadbandAPI2.Controllers
{

    [Route("v1/payments")]
    [ApiController]
    [ServiceFilter(typeof(JwtFilter))]
    public class PaymentController : Controller
    {

        private readonly IPaymentService _paymentService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor; 
        private readonly ConnectionStringResolver _connectionStringResolver;
        public PaymentController(IPaymentService paymentService,IConfiguration configuration,IHttpContextAccessor httpContextAccessor,ConnectionStringResolver connectionStringResolver)
        {
            _paymentService = paymentService;
            _configuration = configuration;
           _httpContextAccessor = httpContextAccessor;
            _connectionStringResolver = connectionStringResolver;
        }

        [HttpPost("paytm/generatetxnid")]
        public async Task<IActionResult> InititateTransaction([FromBody] PaymentTransactionDTO paymentTransactionDTO, [FromQuery] string gateway)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                  .Where(ms => ms.Value.Errors.Count > 0)
                  .Select(ms => new
                  {
                  Field = ms.Key,
                  Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToList()
                  })
                  .ToList();

                return BadRequest(new
                {
                    status = 400,
                    error = errors
                });
            }

            if(string.IsNullOrEmpty(gateway))
            {
                return BadRequest("gateway query param is required");
            }
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;
                if (userid == null)
                {
                    return NotFound("No UserId Found");
                }
               var result= await _paymentService.GenerateTransactionToken(paymentTransactionDTO, userid,gateway);

                string messageTosaveLocally = JsonConvert.SerializeObject(result);

                PaytmMobileAppLog paytmMobileAppLog = new PaytmMobileAppLog
                {
                    TimeStamp = DateTime.Now,
                    MessageTemplate = $"Initiate Transaction for {userid}",
                    Message = messageTosaveLocally,
                    Identifier =userid
                };
               await _paymentService.SaveTransactionLocally(paytmMobileAppLog);
               
            return Ok(new {statusCode = HttpStatusCode.OK,data = result});
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, ex.Message });
            }
        }

        [HttpPost("paytm/validateTxn")]
        public async Task<ActionResult> ValidatePaytmTransaction([FromBody] PaytmResponse paytmResponse)
        {
            bool isValidSignature = false;
            try
            {
                var paytmParms = new Dictionary<string, string>();

                //---USE BANKNAME IN STAGING ONLY
                //  paytmParms.Add("BANKNAME", paytmResponse.BANKNAME);

                if (!paytmResponse.PAYMENTMODE.Equals("UPI"))
                {
                    paytmParms.Add("BANKNAME", paytmResponse.BANKNAME);
                }           
                paytmParms.Add("BANKTXNID", paytmResponse.BANKTXNID);
                //Dont use CheckSUM hash in production
               // paytmParms.Add("CHECKSUMHASH", paytmResponse.CHECKSUMHASH);
                paytmParms.Add("CURRENCY", paytmResponse.CURRENCY);
                paytmParms.Add("GATEWAYNAME", paytmResponse.GATEWAYNAME);
                paytmParms.Add("MID", paytmResponse.MID);
                paytmParms.Add("ORDERID", paytmResponse.ORDERID);
                paytmParms.Add("PAYMENTMODE", paytmResponse.PAYMENTMODE);
                paytmParms.Add("RESPCODE", paytmResponse.RESPCODE);
                paytmParms.Add("RESPMSG", paytmResponse.RESPMSG);
                paytmParms.Add("STATUS", paytmResponse.STATUS);
                paytmParms.Add("TXNAMOUNT", paytmResponse.TXNAMOUNT);
                paytmParms.Add("TXNDATE", paytmResponse.TXNDATE);
                paytmParms.Add("TXNID", paytmResponse.TXNID);


                PaytmValidateTransactionResponseBody paytmValidate = await _paymentService.TransactionStatus(paytmResponse.ORDERID);

                Log.Information("paytmResponse:" + JsonConvert.SerializeObject(paytmResponse));

                Log.Information("paytmValidate:" + JsonConvert.SerializeObject(paytmValidate));

                if (paytmValidate.Body.ResultInfo.ResultStatus.Equals("TXN_SUCCESS"))
                {

                    //----PRODUCTION-----
                    isValidSignature = Checksum.verifySignature(paytmParms, _configuration.GetSection("PaytmCredentials:MerchantKey").Value, paytmResponse.CHECKSUMHASH);

                    Log.Information("Checksum value : " + isValidSignature);

                    if (!isValidSignature)
                    {
                        return NotFound("Invalid Checksum");

                    }
                }

                PaytmMobileAppLog paytmMobileAppLog1 = new PaytmMobileAppLog
                {
                    TimeStamp = DateTime.Now,
                    MessageTemplate = $"Checksum Validation for {paytmValidate.Body.ResultInfo.ResultStatus}",
                    Message = $"Checksum validation failed orderid : {paytmResponse.ORDERID} returned {isValidSignature}",
                    Identifier = paytmResponse.ORDERID
                };

                await _paymentService.SaveTransactionLocally(paytmMobileAppLog1);

                var httpContext = HttpContext;
                string branchId = httpContext.Items["branchId"] as string;

                PaytmPaymentResponse paymentResponse =await _paymentService.UpdatePaytmTransaction(paytmValidate,paytmResponse.BANKTXNID,paytmResponse,branchId);

                Log.Information($"Payment response: {JsonConvert.SerializeObject(paymentResponse)}");
                
              return Ok(new { status = paytmValidate.Body.ResultInfo.ResultStatus, Body = paymentResponse });
                           
            }catch(DataNotFoundException ex)
            {
                Log.Information("SPECIFIC ERROR " +ex.ToString());
                return StatusCode(404, new { statusCode = HttpStatusCode.NOT_FOUND, ex.Message });
            }
            catch (Exception ex)
            {
                Log.Information("20Jan: " + ex.ToString());
                Log.Error("20Jan: "+ex.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, ex.Message });
            }
        }



        [HttpPost("paytm/checkPaytmTxnStatus/{orderId}")]

        public async Task<ActionResult> CheckPaytmTransactionStatus([FromRoute] string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return BadRequest("Order ID Required");
            }

            try
            {
                var responose = await _paymentService.TransactionStatus(orderId);
              
                return Ok(responose);
            }

            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, ex.Message });
            }
        }

        [HttpGet("billPaymentDetails")]

        public async Task<ActionResult> GetSubscriberBillPaymentDetails()
        {
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;

               // userid = "DMP-SCLX7200";
                var billPaymentsDetails = await _paymentService.GetBillPaymentDetails(userid);
                
                return Ok(new { statusCode = HttpStatusCode.OK,data = billPaymentsDetails});
            }
            catch (DataNotFoundException ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(404, new { statusCode = HttpStatusCode.NOT_FOUND, ex.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, e.Message });
            }
        }

        [HttpGet("transactionsHistory")]

        public async Task<ActionResult> GetSubscriberLast6MonthsTransactions([FromQuery] string status,[FromQuery] bool verify)
        {

            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest("status query param is required");
            }
            
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;

                string branchId = httpContext.Items["branchId"] as string;

                var transactionHistory = await _paymentService.GetLast6MonthsTransactions(userid,status,verify, branchId);

                return Ok(new { statusCode = HttpStatusCode.OK, data = transactionHistory });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, e.Message });
            }
        }

        [HttpPost("update/dynamicqr")]
        [SkipJwtFilter]
        public async Task<ActionResult> AutoUpdateDynamicQR([FromHeader(Name = "username")] string username, [FromHeader(Name = "password")] string password, [FromBody] List<string> userids)
        {

            if (string.IsNullOrEmpty(username))
            {
                return BadRequest("username header field is missing.");
            }

            if (string.IsNullOrEmpty(password))
            {
                return BadRequest("password header field is missing.");
            }

            if (!userids.Any())
            {
                return BadRequest("Atleast one userid is required");
            }

            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;

                string branchId = httpContext.Items["branchId"] as string;

                var connectionString = _connectionStringResolver.setConnectionString(branchId);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;



                TransactionUpdateResponse recipetsAdded = await _paymentService.verifyTransactionsDynamicQR(userids, branchId="DMP", username, password);

                return Ok(new { statusCode = HttpStatusCode.OK,message =recipetsAdded.message,  data = recipetsAdded.billPaymentReciepts });
            }
            catch (InvalidCredentialsException e)
            {
                return StatusCode(401, new { statusCode = HttpStatusCode.UNAUTHORIZED, e.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, e.Message });
            }
        }


    }
}
