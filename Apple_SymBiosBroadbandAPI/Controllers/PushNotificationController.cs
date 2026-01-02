 using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;
using SymBiosBroadbandAPI2.Repository;

namespace SymBiosBroadbandAPI2.Controllers
{
    [Route("v1/notification")]
    [ApiController]
    public class PushNotificationController : Controller
    {

        private readonly PushNotificationService _notificationService;

        public PushNotificationController(PushNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("all")]
        public async Task<ActionResult> SendPushNotificationToSubscribers([FromBody] PushNotificationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                string response = await _notificationService.SentPushNotificationToAll(request);
                return Ok(response);

            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpPost("addFCMToken")]
        public async Task<ActionResult> SaveFCMToken([FromBody] PushNotificationMaster pushNotification)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                pushNotification.CreatedAt = DateTime.Now; 
                string response = await _notificationService.SaveFCMToken(pushNotification);

                return Ok(new { StatusCode = HttpStatusCode.OK, message = response });

            }catch(DataAlreadyExistException e)
            {
                return StatusCode(409, new { StatusCode = HttpStatusCode.CONFLICT, message = e.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }

        }

        [HttpPost("sendNotificationLocation")]
        public async Task<ActionResult> SendPushNotificationBasedOnLocation([FromBody]PushNotificationRequest request)
        {
            try
            {
                string response = await _notificationService.SendPushNoticationBasedOnLocation(request);

                return Ok(response);
            }
            catch (FirebaseMessagingException ex)
            {
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }

        [HttpPost("sendNotification")]

        public async Task<ActionResult> SendPushNotificationToUser([FromBody] PushNotificationRequest request, [FromQuery] string userid)
        {
            if (!ModelState.IsValid)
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

            if (string.IsNullOrEmpty(userid))
            {
                return BadRequest(new { status = HttpStatusCode.BAD_REQUEST, error = new { message = "userid query params is required" } });
            }

            try
            {
                string response = await _notificationService.SendPushNotification(request,userid);

                return Ok(new { StatusCode = HttpStatusCode.OK, message = response });
            }
            catch (FirebaseMessagingException ex)
            {
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = ex.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR, message = e.Message });
            }
        }
    }
}
