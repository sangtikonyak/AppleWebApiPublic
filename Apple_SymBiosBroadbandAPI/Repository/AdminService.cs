
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SymBiosBroadbandAPI2.Repository
{
    public class AdminService : IAdminService
    {
        private readonly IConfiguration _configuration;
        private readonly APPLE_MULTILOCATIONSContext _context;
        public AdminService(IConfiguration configuration,APPLE_MULTILOCATIONSContext context) {

            _configuration = configuration;
            _context = context;
        }
        public async Task<string> AdminLogin(string username, string password)
        {
            try
            {
                var sysmterUser = await _context.Systemusermasters.Where(u => u.Empid.Equals(username) && u.Status.Equals("A")).FirstOrDefaultAsync();

                if (sysmterUser == null)
                {
                    throw new UserNotFoundException("No User Found");
                }

                var token = CreateToken(sysmterUser);

                if (token == null)
                {
                    throw new Exception("Error Creating Token");
                }

                return token.ToString();    
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }

        private string CreateToken(Models.MULTModel.APPLE_MULTILOCATIONS.Systemusermaster user)

        {
            string jwt = "";
            try
            {
                List<Claim> claimList = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.Empid),
                    new Claim(ClaimTypes.NameIdentifier,user.Name),
                    new Claim("priv",user.Priv.ToString())

            };
                var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration.GetSection("Appsettings:Token").Value));

                var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

                var token = new JwtSecurityToken(
                    claims: claimList,

                    signingCredentials: cred,
                    expires: DateTime.Now.AddMonths(6)
                    );
                jwt = new JwtSecurityTokenHandler().WriteToken(token);

            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"Error creating token: {ex.Message}");
            }
            return jwt;
        }
    }
}
