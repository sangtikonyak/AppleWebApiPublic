using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Jwt_Filter;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.Repository;
using SymBiosBroadbandAPI2.Utility;

namespace SymBiosBroadbandAPI2.Controllers
{
    [Route("v1/user")]
    [ApiController]
    [ServiceFilter(typeof(JwtFilter))]
    public class UserController : ControllerBase
    {
      

        private readonly IUserService _userService;
        private readonly TwentyFourOnlineService twentyFourOnlineService;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly SettingsReader settingsReader;

        public UserController(IUserService userService,TwentyFourOnlineService twentyFourOnlineService,IWebHostEnvironment webHostEnvironment,SettingsReader settingsReader)
        {
            
            this._userService = userService;
            this.twentyFourOnlineService = twentyFourOnlineService;
            this.webHostEnvironment = webHostEnvironment;
            this.settingsReader = settingsReader;   
        }

        [HttpGet("user-details")]

        public async Task<IActionResult> GetUserDetail()
        {
            var httpContext = HttpContext;
            string userid = httpContext.Items["userid"] as string;
            string branchID = httpContext.Items["branchId"] as string;

           // string staticLoc = "KOH,DMP,MKG";
            if (userid == null || branchID == null)
            {
                return NotFound("No UserId Found");
            }

            try
            {
                //if (staticLoc.Contains(branchID))
                //{
                //    userid = "DMP-SCLX7200";
                //}
                //else
                //{
                //    userid = "NLTSG1036";
                //}
                 
         var result = await  _userService.GetUserDetails(userid);

                return Ok(new { statusCode = HttpStatusCode.OK, data = result });
            }catch(DataNotFoundException ex)
            {
                return NotFound( new {statusCode = HttpStatusCode.NOT_FOUND, message = ex.Message});
            }catch(UserNotFoundException ex)
            {
                return BadRequest(new { statusCode = HttpStatusCode.NOT_FOUND, ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode( 500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, ex.Message });
            }

        }

        [HttpGet("getPaymentDetails")]
        public async Task<ActionResult> FetchUserPaymentsDetails()
        {

            var httpContext = HttpContext;
            string userId = httpContext.Items["userid"] as string;
            //string userId = "DMP-SCLX7200";

            if (string.IsNullOrEmpty(userId))
            {
                return StatusCode(401,  new { statusCode = HttpStatusCode.UNAUTHORIZED, message = "User ID Not valid or Null" });
            }
            try
            {
                var paymentDetails = await _userService.FetchPaymentDetails(userId);
                return Ok(new { statusCode = HttpStatusCode.OK, data = paymentDetails});

            }
            catch (DataNotFoundException e)
            {
                return NotFound(new { statusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("recipt-details/{receiptId}")]
        public async Task<ActionResult<Receiptdetail>> FetchReceiptDetailsByReceiptId (string receiptId)
        {
            if (string.IsNullOrEmpty(receiptId))
            {
                return BadRequest(new {statusCode = HttpStatusCode.BAD_REQUEST, message = "Receipt Id params Required" });
            }

            try
            {
                var httpContext = HttpContext;
                string branchID = httpContext.Items["branchId"] as string;
                PaymentReceiptDTO receiptdetail = await _userService.FetchReceiptDetailsByReceiptId(receiptId, branchID);
                return StatusCode(200, new { statusCode = HttpStatusCode.OK, data = receiptdetail });
                
            }catch(DataNotFoundException e)
            {
                return StatusCode(404,new {statusCode= HttpStatusCode.NOT_FOUND, message = e.Message});
            }catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new {statusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("getServicerecord/{userid}")]
        public async Task<ActionResult<IEnumerable<Servicecallrecord>>> GetServiceRecord()
        {
            try
            {
                var httpContext = HttpContext;
                string userId = httpContext.Items["userid"] as string;

                IEnumerable<Servicecallrecord> servicecallrecords = await _userService.FetchServiceCallRecord(userId);
                if (servicecallrecords.Count() < 1)
                {
                    return StatusCode(404, new { status = HttpStatusCode.NOT_FOUND,  message = "No Data Found" });
                }
                return Ok(new {stausCode = HttpStatusCode.OK, data  = servicecallrecords});
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { stausCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message});
            }
        }

        [HttpGet("billPlans")]

        public async Task<ActionResult<IEnumerable<Billplan>>> FetchBillPlans()
        {
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;
                var activeBillPlans = await _userService.FetchActiveBillPlans(userid);
                return Ok(new {statusCode = HttpStatusCode.OK,data = activeBillPlans});   
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { stausCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message });
            }
        }

        [HttpPost("updateBillPlan")]

        public async Task<ActionResult<string>> UpdateUserBillPlans(UserBillingInfoDTO userBillingInfoDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;
                string result = await _userService.UpdateUserBillPlans(userid, userBillingInfoDTO);
                if (result.Contains("FAILED"))
                {
                    return StatusCode(304, new { statusCode = HttpStatusCode.DUPLICATE_ENTRY, data = "Cannot perfrom update because of duplicate Entries" });
                }
                return Ok(new { statusCode = HttpStatusCode.OK, data = result });
            } catch (DataNotFoundException e)
            {
                return StatusCode(404, new { StatusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            } catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("MyBills")]
        public async Task<ActionResult> GetSubscriberBillsForLast11Months()
        {
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;
                List<BillDetailsDTO> billDetails = await _userService.GetSubscriberBillsForLast11Months(userid);

                return Ok(new { statusCode = HttpStatusCode.OK, data = billDetails });
            }catch(DataNotFoundException e)
            {
                return StatusCode(404, new { StatusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("DynamicQR")]
        public async Task<ActionResult<string>> GetSubscriberDynamicQR([FromQuery]string billNumber,[FromQuery]string billCycleId)
        {
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;
                string billPDF = await _userService.FetchDynamicBillPDF(billNumber, billCycleId,userid);
                return Ok(new { StatusCode = HttpStatusCode.OK, data = billPDF });
            }catch(DataNotFoundException e)
            {
                return StatusCode(404, new { StatusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            }catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("internetUsage/{userid}")]

        public async Task<ActionResult> GetSubscriberInternetUsage(string userid)
        {
            try
            {
                return Ok(await _userService.GetSubscriberCurrentMonthInternetUsage(userid));
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpPost("sendPushNotification")]
        public async Task<ActionResult> SendPushNotificationToSubscribers([FromBody] PushNotificationRequest request)
        {
            try
            {
                string response = await _userService.SentPushNotificationToAll(request); 
                return Ok(response);

            }catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("getAvailableOTTs/{billPlanId}")]

        public async Task<ActionResult<AddonMasterDTO>> GetAvailableOTTs([FromRoute] string billPlanId)
        {
            try
            {
                List<AddonMasterDTO> addonMasterDTO = await _userService.GetActiveOTTByBillPlanId(billPlanId);

                return Ok(new { statusCode = HttpStatusCode.OK, data = addonMasterDTO });
            }
            catch (DataNotFoundException e)
            {
                return StatusCode(404, new { StatusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpPost("add-feedback")]

        public async Task<ActionResult> AddFeedback([FromBody] FeedbackDTO mobileApp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;

                SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFeedback mobileAppFeedback = new Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFeedback();
                mobileAppFeedback.Userid = userid;
                mobileAppFeedback.TimeStamp =DateTime.Now;
                mobileAppFeedback.Title = mobileApp.Title;
                mobileAppFeedback.Message = mobileApp.Message;  
                string response = await _userService.AddFeedback(mobileAppFeedback);
                return Ok(new { statusCode = HttpStatusCode.OK, data = response });
            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpGet("faq")]

        public async Task<ActionResult<List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFaq>>> GetActiveFAQ()
        {
            try
            {

                List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFaq> faqs = await _userService.GetFAQ();
                return Ok(new { statusCode = HttpStatusCode.OK, data = faqs });

            }
            catch(Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message });
            }
        }

        [HttpGet("banners")]

        public async Task<ActionResult<List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBanner>>> GetAllActiveBanners()
        {
            try
            {
                var activeBanners = await _userService.GetActiveBanners();
                return Ok(new { statusCode = HttpStatusCode.OK, data = activeBanners });

            }
            catch(Exception ex)
            {
                Log.Error(ex.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message });
            }
        }

        [HttpGet("service-request/issue/categories")]

        public async Task<ActionResult> FetchIssueCategory()
        {
            try
            {
               var categories = await _userService.GetIssueCategory();

                return Ok(new { statusCode = HttpStatusCode.OK, data = categories });

            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = "INTERNAL SERVER ERROR" });
            }
        }

        [HttpPost("service-request/raise")]

        public async Task<ActionResult> RaiseServiceRequest([FromForm] RaiseServiceRequestDTO raiseServiceRequest)
        {
          

            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var httpContext = HttpContext;
            string userid = httpContext.Items["userid"] as string;

            string name  = httpContext.Items["name"] as string;
            string uploadPath = string.Empty;

            try
            {

                //|| 

                if (raiseServiceRequest.file != null )
                {

                    if(raiseServiceRequest.file.Length == 0)
                    {
                        return BadRequest("please provide valid file");
                    }

                    long maxFileSize = 5 * 1024 * 1024;  // 5 MB in bytes

                    // Check if the file size exceeds the maximum allowed size
                    if (raiseServiceRequest.file.Length > maxFileSize)
                    {
                        return BadRequest("File size exceeds the 5MB limit");
                    }

                    var allowedExtension = new[] { ".jpg", ".png", ".jpeg",".pdf" };
                    string fileExtension = Path.GetExtension(raiseServiceRequest.file.FileName).ToLowerInvariant();

                    if (!allowedExtension.Contains(fileExtension))
                    {
                        return BadRequest("Format not accepted");
                    }

                    if (webHostEnvironment.IsDevelopment())
                    {
                        uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "SR uploads");
                    }
                    else
                    {
                        uploadPath = settingsReader.GetServerSRUploadsPath();
                      //  uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "SR uploads");
                    }
                      

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    Random random = new Random();
                    int randomNumber = random.Next(100, 999);

                    string currentDate = DateTime.Now.ToString("ddMMM"); // 03 Jan

                    var filename = userid + "_" + currentDate + randomNumber + fileExtension;

                    var filepath = Path.Combine(uploadPath, filename);

                    using (var stream = new FileStream(filepath, FileMode.Create))
                    {
                        Log.Information("SR UPLOADS : filepath "+ filepath);
                        await raiseServiceRequest.file.CopyToAsync(stream);
                    }

                    raiseServiceRequest.filename = filename;


                }


                var responseData = await _userService.AddServiceRequestRecord(raiseServiceRequest, userid,name);

                return Ok(new { statusCode = HttpStatusCode.OK, data = responseData });
            } catch (Exception ex) {
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = "INTERNAL SERVER ERROR" });
            }          
        }

        [HttpGet("currentInternetUsage")]
        public async Task<ActionResult> GetCurrentInternetUsage()
        {
            try
            {
                var httpContext = HttpContext;
                string username = httpContext.Items["username"] as string;

                if (string.IsNullOrEmpty(username))
                {
                   return Ok(new { statusCode = HttpStatusCode.OK, message = "username not found" });
                }
                var response = await twentyFourOnlineService.GetSubscriberCurrentUsageDetails(username.ToLowerInvariant());
                return Ok(new { statusCode = HttpStatusCode.OK, data = response });
            }
            catch (DataNotFoundException e)
            {
                Log.Error(e.ToString());
                return StatusCode(404, new { StatusCode = HttpStatusCode.NOT_FOUND, message = e.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }
        

        [HttpGet("service-request/listing")]
        public async Task<ActionResult> FecthLatest10SR()
        {
            try
            {

                var httpContext = HttpContext;
                string userid = httpContext.Items["userid"] as string;

                var response = await _userService.FetchLatest10ServiceRecords(userid);
                return Ok(new { statusCode = HttpStatusCode.OK, data = response });

            }
            catch(Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }
    }
}
