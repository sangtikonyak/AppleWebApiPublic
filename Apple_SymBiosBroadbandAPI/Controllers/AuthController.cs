
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Jwt_Filter;
using SymBiosBroadbandAPI2.OTPService;
using SymBiosBroadbandAPI2.Repository;
using SymBiosBroadbandAPI2.Utility;


namespace SymBiosBroadbandAPI2.Controllers
{
    [Route("v1/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;
        private readonly OtpService _otpService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ConnectionStringResolver _connectionStringResolver;

        //Remove After user
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDBContext _applicationDbContext;

        private readonly Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext _MULTILOCATIONSContext;
        private readonly ILogger<AuthController> _logger;

        private readonly MessagingUtility messagingUtility;
        public AuthController(IAuthService authService,OtpService otpService,IHttpContextAccessor httpContextAccessor,ConnectionStringResolver connectionStringResolver,ApplicationDBContext applicationDB,IUnitOfWork unitOfWork, Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext mULTILOCATIONSContext,ILogger<AuthController> logger,MessagingUtility messagingUtility)
        {
            this._authService = authService;
            this._otpService = otpService;
            this._httpContextAccessor = httpContextAccessor;
            this._connectionStringResolver = connectionStringResolver;
            _applicationDbContext = applicationDB;
            _unitOfWork = unitOfWork;
            _MULTILOCATIONSContext = mULTILOCATIONSContext;
            _logger = logger;
            this.messagingUtility = messagingUtility;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new {status = 400, error = new{
                    messsage = "Request Body required"
                }
            });
            }
            try
            {
                string locationCode = userDTO.location;

                var connectionString = _connectionStringResolver.setConnectionString(locationCode);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                string jwt = await _authService.Login(userDTO);
                return Ok(new { status = 200,message="Success", data = new { token = jwt } });
            }
            catch (InvalidCredentialsException e)
            {
                return StatusCode(401,new {status = 401, error = new { message = e.Message } });
            }
            catch (UserNotFoundException e)
            {
                return NotFound(new {status = 404, error = new { message = e.Message } });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new {status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("login/otp/{mobile}")]
         
        public async Task<ActionResult<List<string>>> GetRegisterdAccountId([FromRoute]string mobile)
        {
            try
            {

                if (string.IsNullOrEmpty(mobile))
                {
                    return BadRequest("Mobile Number Required");
                }else if(mobile.Length < 10)
                {
                    return BadRequest("Mobile number should be 10 to 12 digits");
                }

                return Ok(mobile);
            }catch(Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { status = 500, error = new { message = ex.Message } });
            }
        }

        [HttpPost("reset-password")]
        [ServiceFilter(typeof(JwtFilter))]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDTO resetPasswordDTO)
        {
            if(!ModelState.IsValid ) {

                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "Request Body not valid"
                    }
                });
            }
            if (resetPasswordDTO == null || HttpContext.Request.ContentLength == 0)
            {
                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "Request Body required"
                    }
                });
            }
            if (!resetPasswordDTO.ConfirmPassword.Equals(resetPasswordDTO.NewPassword))
            {
                throw new Exception("confirmPassWord And New PassWord does not match");
            }

            try
            {

                string userId = HttpContext.Items["userid"] as string;

                if (string.IsNullOrEmpty(userId))
                {
                    return StatusCode(401,new { status = 401, error = new {message = "Invalid or User Id not Found"} });
                }

                string jwtToken = await _authService.ResetPassword(resetPasswordDTO, userId);
                return StatusCode(200, new { status = 200, message = "Success", data = new { token = jwtToken } });
            }catch(InvalidCredentialsException e) {
                return StatusCode(401, new {status = 401, error = new { message = e.Message } });
            }catch(UserNotFoundException e)
            {
                return StatusCode(404, new {status = 404, error = new { message = e.Message } });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new {status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<string>> ForgotPassword([FromBody] ForgotPasswordDTO forgotPasswordDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "Request Body not valid"
                    }
                });
            }
        
            try
            {
                string loc = string.Empty;
                if (forgotPasswordDTO.userId.Contains("-"))
                {
                    string[] parts = forgotPasswordDTO.userId.Split('-');

                    loc = parts[0];
                }
                else
                {
                    loc = "MULT";
                }
                var connectionString = _connectionStringResolver.setConnectionString(loc);
                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;
                string response = await _authService.ForgotPassword(forgotPasswordDTO);
                return StatusCode(201, new { status = 200, message = response  });

            }catch(UserNotFoundException e)
            {
                return StatusCode(404,new { status = 404, error = new { message = e.Message } } );
            }catch(DataAlreadyExistException e)
            {
                return StatusCode(409, new { status = 409, error = new { message = e.Message } });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500,new { status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("sendOtp/{userId}")]
        public async Task<ActionResult> SendOtp([FromRoute]string userId)
        {
            if(string.IsNullOrEmpty(userId))
            {
                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "userid Params required"
                    }
                });
            }
            try {
                string loc = string.Empty;
                if (userId.Contains("-"))
                {
                    string[] parts = userId.Split('-');

                    loc = parts[0];
                }
                else
                {
                    loc = "MULT";
                }
                var connectionString = _connectionStringResolver.setConnectionString(loc);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                var response = await _authService.SendOtp(userId);

                return StatusCode(200, new { status = 200, message = response });


            }catch(UserNotFoundException e)
            {
                return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND, error = new { message = e.Message } });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500,new { status = 500, error = new { message = e.Message } });
            }
        }
        [HttpPost("email/sendOtp/{userId}")]
        public async Task<ActionResult> SendOtpEmail(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "userid Params required"
                    }
                });
            }
            try
            {
                string loc = string.Empty;
                if (userId.Contains("-"))
                {
                    string[] parts = userId.Split('-');

                    loc = parts[0];
                }
                else
                {
                    loc = "MULT";
                }
                var connectionString = _connectionStringResolver.setConnectionString(loc);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                string response = await _authService.SentOtpEmail(userId);

                return StatusCode(200, new { status = 200, message = response });
          

            }
            catch (UserNotFoundException e)
            {
                return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND, error = new { message = e.Message } });
            }catch(EmailNotFoundException e)
            {
                return StatusCode(403, new { status = HttpStatusCode.FORBIDDEN, error = new { message = e.Message } });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("validate-otp/{otp}")]
        public ActionResult ValidateOtp(string otp, [FromQuery] string userid)
        {
            if(string.IsNullOrEmpty(otp))
            {
                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "Otp params required"
                    }
                });
            }
            try
            {
                var cacheOTP =_otpService.RetrieveOtp(userid).ToString();
                if (otp.Equals(cacheOTP))
                {
                    _otpService.RemoveOtp(userid);
                    return Ok(new {
                        type = "success",
                        message = "Opt Matched "
                    });
                }
                else
                {
                    return StatusCode(404,new
                    {
                        type = "failed",
                        error = new {
                            message = "Invalid Otp"
                        }
                       
                    });
                }


            }catch(NullReferenceException e)
            {
                return StatusCode(500, new { status = HttpStatusCode.INTERNAL_SERVER_ERROR, error = new { message = "OTP HAS EXPIRED" } });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());

                return StatusCode(500, new { status = 500, error = new { message = e.Message } });
            }

        }

        [HttpPost("signin/otp")]
        public async Task<ActionResult> SignInOtp([FromQuery] string location, [FromQuery] string mobile)
        {
            string message = string.Empty;
            try
            {
                var connectionString = _connectionStringResolver.setConnectionString(location);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                bool isOtpSent = await _authService.SentSignInOtp(mobile);
                if (isOtpSent)
                {
                     message =  "Otp Sent to Registered Number";
                    return StatusCode(200, new { status = 200, message = message });
                }

                message = "Failed Sending OTP";
               
                return StatusCode(200, new { status = HttpStatusCode.INTERNAL_SERVER_ERROR, message = message });

            }catch(UserNotFoundException e)
            {
                return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND, error = new { message = e.Message } });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());

                return StatusCode(500, new { status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("signin/accounts")]
        public async Task<ActionResult> GetRegisteredUserIDs([FromQuery] string location, [FromQuery] string mobile)
        {
            try
            {
                var connectionString = _connectionStringResolver.setConnectionString(location);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                var accounts = await _authService.GetRegistedAccountIdByMobile(mobile);


                return StatusCode(200, new { status = 200, data = accounts });

            }
            catch (UserNotFoundException e)
            {
                return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND, error = new { message = e.Message } });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());

                return StatusCode(500, new { status = 500, error = new { message = e.Message } });
            }
        }

        [HttpPost("signin/login")]

        public async Task<ActionResult> LoginWithOtp([FromBody] SignInWithOtp signInWithOtp)
        {

            if (!ModelState.IsValid)
            {

                return BadRequest(new
                {
                    status = 400,
                    error = new
                    {
                        messsage = "Request Body not valid"
                    }
                });
            }

            try
            {
                var connectionString = _connectionStringResolver.setConnectionString(signInWithOtp.Location);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                string jwt = await _authService.LoginWithOtp(signInWithOtp);
                return Ok(new { status = 200, message = "Success", data = new { token = jwt } });
            }
            catch (UserNotFoundException e)
            {
                return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND, error = new { message = e.Message } });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());

                return StatusCode(500, new { status = 500, error = new { message = e.Message } });
            }
        }

        [HttpGet("locations")]

        public async Task<IActionResult> GetActiveSubscriberLocations()
        {
            try
            {

                var locations = await _authService.GetActiveLocations();
                return Ok(new { status = HttpStatusCode.OK, message = "Success", data = new { locations = locations } });

            }
            catch(Exception e)
            {
                return StatusCode(500, new { status = 500, error = new { message ="Something Went wrong!. Please try agagin later."} });
            }
        }

        //[HttpPost("test")]
        //public async Task<ActionResult> TestFunctin()
        //{
        //    string maxReceiptId = string.Empty;
        //    string strNewReceiptID = string.Empty;


        //    try
        //    {
        //        //throw new Exception("Logger test Exception");

        //        //var connectionString = _connectionStringResolver.setConnectionString("DMP");

        //        //_httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;


        //        ////_unitOfWork.SetApplicationDBContext(_applicationDbContext);
        //        //await _unitOfWork.BeginTransactionAsync();



        //        //string receiptNumber = "mobileAppTestRecieptDetails";

        //        ////string strNewReceiptID = "RCX-";

        //        //maxReceiptId = await _applicationDbContext.Receiptdetails.Select(rd => rd.Receiptid.Substring(4, 6)).MaxAsync();

        //        //if (string.IsNullOrEmpty(maxReceiptId))
        //        //{
        //        //    strNewReceiptID += "100001";

        //        //}
        //        //else
        //        //{

        //        //    string maxReceiptidincrement = (Convert.ToInt32(maxReceiptId) + 1).ToString();

        //        //    strNewReceiptID += maxReceiptidincrement;
        //        //}

        //        //Receiptdetail receiptdetailFromDB = await _applicationDbContext.Receiptdetails.Where(rd => rd.Receiptnumber.Equals(receiptNumber)).FirstOrDefaultAsync();

        //        //string receiptDetailInsertQuery = "INSERT INTO RECEIPTDETAILS (userid,receiptid,receiptnumber, amount, INSTRUMENT,remarks,paymentdate,modon) VALUES (@userid,@receiptid,@receiptnumber, @amount,@INSTRUMENT,@remarks,@paymentdate,@modon)";

        //        //string subscriberLedgerQuery = "INSERT INTO SUBSCRIBERLEDGER (userid,specifications,cr,dr,instrumentid,modon) VALUES (@userid,@specifications,@cr,@dr,@instrumentid,@modon)";

        //        //if (receiptdetailFromDB == null)
        //        //{


        //        //    await _applicationDbContext.Database.ExecuteSqlRawAsync(receiptDetailInsertQuery,
        //        //        new SqlParameter("@userid", "DMP-SCLX1000"),
        //        //        new SqlParameter("@receiptid", strNewReceiptID),
        //        //        new SqlParameter("@receiptnumber", receiptNumber),
        //        //        new SqlParameter("@amount", 1.00),
        //        //        new SqlParameter("@INSTRUMENT", "ONLINE PAY"),
        //        //        new SqlParameter("@remarks", "TEST"),
        //        //        new SqlParameter("@paymentdate", DateTime.Now),
        //        //        new SqlParameter("@modon", DateTime.Now));

        //        //    await _applicationDbContext.Database.ExecuteSqlRawAsync(subscriberLedgerQuery,
        //        //        new SqlParameter("@userid", "DMP-SCLX1000"),
        //        //        new SqlParameter("@specifications", $"Payment Received: Receipt No:  {receiptNumber}"),
        //        //        new SqlParameter("@cr", "0"),
        //        //        new SqlParameter("@dr", "1"),
        //        //        new SqlParameter("@instrumentid", strNewReceiptID),
        //        //        new SqlParameter("@modon", DateTime.Now)
        //        //        );

        //        //}

        //        //await _unitOfWork.CommitTransactionAsync();

        //        //int response = await _unitOfWork.SaveChangesAsync();

        //        ////  int response = await _applicationDbContext.SaveChangesAsync();

        //        //// await Task.Delay(10000);

        //        //return Ok(new { strNewReceiptID, receiptdetailFromDB, response });
        //        // return Ok("after 10 sec");

        //        return Ok("OK");

        //    }
        //    catch (Exception e)
        //    {
        //        //await _unitOfWork.RollBackAsync();

        //        Log.Error(e.ToString());
        //       // _logger.LogError(e, " Error This is a Test Error");
        //        return StatusCode(500, new { status = 500, error = new { message = e.Message } });
        //    }

        //}

        [HttpGet("version")]       
        public async Task<IActionResult> FetchLatestAppVersion()
        {
            try
            {
                var version = await _authService.FecthAppVersion();
                return Ok(new { status = 200, data = version });
            }catch(Exception e)
            {
                return StatusCode(500, new { status = HttpStatusCode.INTERNAL_SERVER_ERROR, error = new { message = e.Message } });
            }
        }
        
    }
}
