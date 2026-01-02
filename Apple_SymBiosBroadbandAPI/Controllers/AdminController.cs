
using Microsoft.AspNetCore.Mvc;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Repository;

namespace SymBiosBroadbandAPI2.Controllers
{
    [Route("v1/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        private readonly ConnectionStringResolver _connectionStringResolver;

        private readonly IHttpContextAccessor _httpContextAccessor;
        public AdminController(IAdminService adminService, ConnectionStringResolver connectionStringResolver, IHttpContextAccessor httpContextAccessor)
        {
            _adminService = adminService;
            _connectionStringResolver = connectionStringResolver;
            _httpContextAccessor = httpContextAccessor;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {

            if (!ModelState.IsValid)
            {
                // Collect the error messages for missing fields
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                // Create a custom error response indicating validation errors
                return BadRequest(new
                {
                    status = HttpStatusCode.BAD_REQUEST,
                    title = "One or more validation errors occurred.",
                    errors = ModelState
                });
            }

            try
            {
                var connectionString = _connectionStringResolver.setConnectionString(login.location);

                _httpContextAccessor.HttpContext.Items["ConnString"] = connectionString;

                var jwt = await _adminService.AdminLogin(login.Userid, login.Password);
                return Ok(new { status = HttpStatusCode.OK, data = new { token = jwt } });
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(new { status = 404, error = new { message = ex.Message } });
            }
            catch (Exception ex)
            {
                return NotFound(new { status = HttpStatusCode.INTERNAL_SERVER_ERROR, error = new { message = "Something went wrong! Please try again later." } });
            }
        }
    }
}
