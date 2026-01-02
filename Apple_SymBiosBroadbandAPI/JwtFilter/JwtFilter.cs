using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using SymBiosBroadbandAPI2.DBContextConfig;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SymBiosBroadbandAPI2.Jwt_Filter
{
    public class JwtFilter : Attribute, IAsyncActionFilter
    {

        private readonly IConfiguration _configuration;

        private readonly ConnectionStringResolver _connectionStringResolver;
       

        public JwtFilter(IConfiguration configuration,ConnectionStringResolver connectionStringResolver)
        {
            this._configuration = configuration;
             _connectionStringResolver = connectionStringResolver;  
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            var httpContext = context.HttpContext;

            var hasSkipFilter = context.ActionDescriptor.EndpointMetadata
                .Any(m => m is SkipJwtFilterAttribute);

            if (hasSkipFilter)
            {
                await next();
                return;
            }

            var authHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();
            
            if (httpContext.Request.Method == "OPTIONS")
            {
                context.Result = new OkResult();
                return;
            }

            if( authHeader==null || !authHeader.StartsWith("Bearer"))
            {
                context.Result = new UnauthorizedObjectResult("Invalid Token or Missing Token");
                return;
            }

            var token = authHeader.Substring(7);

            try
            {

                var tokenHandler = new JwtSecurityTokenHandler();

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration.GetSection("Appsettings:Token").Value)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                   
                    ClockSkew = TimeSpan.Zero
                };

                var claimsPrincipal = tokenHandler.ValidateToken(token, validationParameters, out _);

                var userid = claimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();
                //Debug.WriteLine("email from token : " + userid.Value);

                var username = claimsPrincipal?.FindFirst(ClaimTypes.Name).Value.ToString();

                var branchId = claimsPrincipal?.Claims.FirstOrDefault(c => c.Type == "BranchId")?.Value;

                var name = claimsPrincipal?.Claims.FirstOrDefault(c => c.Type == "Name")?.Value;

                if (branchId != null && !string.IsNullOrEmpty(userid))
                {
                
                    var connectionString = _connectionStringResolver.setConnectionString(branchId);

                    httpContext.Items["ConnString"] = connectionString;
                    httpContext.Items["userid"] = userid.ToUpperInvariant();
                    httpContext.Items["branchId"] = branchId.ToString();
                    httpContext.Items["username"] = username;
                    httpContext.Items["name"] = name;
                    await next();
                }
                else
                {
                    throw new InvalidOperationException("Error fetching Userid from token");
                }


            }
            catch (SecurityTokenException)
            {
                // If the token is invalid or failed verification, return Forbidden (403)
                context.Result = new ObjectResult("Token is invalid or expired")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
            catch (InvalidOperationException e)
            {
                context.Result = new ObjectResult("Internal Server Error")
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
            catch(System.Exception e)
            {
                context.Result = new UnauthorizedObjectResult("Invalid Token or missing token");
            }

        }
    }
}
