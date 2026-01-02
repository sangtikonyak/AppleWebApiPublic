
using Microsoft.IdentityModel.Tokens;
using SymBiosBroadbandAPI2.CustomExceptions;
using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.PasswordSecurity;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RestSharp;
using SymBiosBroadbandAPI2.OTPService;
using System.Net;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.DBContextConfig;
using System.Text;
using SymBiosBroadbandAPI2.Utility;


namespace SymBiosBroadbandAPI2.Repository
{
    public class IAuthServiceImpl : IAuthService
    {

        public readonly ApplicationDBContext _context;

        private readonly IConfiguration _configuration;

        private readonly OtpService _otpService;

        private readonly MessagingUtility _messagingUtility;

        private readonly SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext _MULTILOCATIONSContext;


        public IAuthServiceImpl(ApplicationDBContext context, IConfiguration configuration, OtpService otpService,MessagingUtility messagingUtility, SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.APPLE_MULTILOCATIONSContext _MULTILOCATIONSContext)
        {
            this._context = context;
            this._configuration = configuration;
            this._otpService = otpService;
            this._messagingUtility = messagingUtility;
            this._MULTILOCATIONSContext = _MULTILOCATIONSContext;
        }
        public async Task<string> Login(LoginDTO userDTO)
        {
            string jwt = "";
            try {
                if(userDTO.location.Length < 4)
                {                 
                   userDTO.Userid = userDTO.location.ToUpper() + "-SCLX" + userDTO.Userid;           
                }
                else
                {
                    userDTO.Userid = userDTO.location.ToUpper() + userDTO.Userid;
                }

                // Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um=> um.Userid.Equals(userDTO.Userid) && um.Status != "P" && (um.PasswordCreated == true || um.PasswordCreated == null));
                Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um => um.Userid.Equals(userDTO.Userid) && um.Status != "P");
                if (user == null)
            {
                throw new UserNotFoundException("User not Found");
            }
                Debug.WriteLine("password login : "+user.Password);
            string u_password = Encryption.Encrypt(userDTO.Password, 20);
            bool isValidUser = VerifyUser(user.Password, u_password);
            if (!isValidUser)
            {
                throw new InvalidCredentialsException("Invalid Password");
            }
            else
            {
                jwt = CreateToken(user);
            }
         }catch (Exception ex)
            {
                throw;   
            }

            if(string.IsNullOrEmpty(jwt))
            {
                throw new Exception("jwt not created");
            }

            return jwt;
        }

     
        private bool VerifyUser(string password,string encryptedPassword)
        {
          
            return password.Equals(encryptedPassword) ;
        }
        private string CreateToken(Usermaster user)

        {
            string jwt = "";
            try
            {
                List<Claim> claimList = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.Username),
                new Claim("Name",user.Name),
                new Claim(ClaimTypes.NameIdentifier,user.Userid),
               new Claim("BranchId",user.Branchid)
               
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

        public async Task<string> ResetPassword(ResetPasswordDTO resetPasswordDTO, string userId)
        {
            string token = "";
            try
            {
                Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um => um.Userid.Equals(userId));
                if (user == null)
                {
                    throw new UserNotFoundException("User Not Found");
                }
                string encryptedPassword = Encryption.Encrypt(resetPasswordDTO.ExistingPassword, 20);
                Debug.WriteLine("Ecncrypted password : " + encryptedPassword);
                bool isValid = VerifyUser(encryptedPassword, user.Password);

                if (!isValid)
                {

                    throw new InvalidCredentialsException("Invalid Password");
                }

                string updatePassword = Encryption.Encrypt(resetPasswordDTO.ConfirmPassword, 20);
                user.Password = updatePassword;

              int result =  await _context.SaveChangesAsync();
               if(result > 0)
                {
                    token = CreateToken(user);
                }
                else
                {
                    throw new Exception("Data Not Saved To Database");
                }

                return token;
             }catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<string> ForgotPassword(ForgotPasswordDTO forgotPasswordDTO)
        {
            string message = "";
            try
            {
                Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um=>um.Userid.Equals(forgotPasswordDTO.userId));

                if(user == null)
                {
                    throw new UserNotFoundException("User Not Found");
                }

                string encryptedPassword = Encryption.Encrypt(forgotPasswordDTO.NewPassword, 20);
                if (user.Password.Equals(encryptedPassword))
                {
                    throw new DataAlreadyExistException("Password already exist");
                }
                
                if(forgotPasswordDTO.IsPasswordCreated == true)
                {
                    user.PasswordCreated = true;
                }

                user.Password = encryptedPassword;
               
                int result = await _context.SaveChangesAsync();
                if(result <= 0)
                {
                    throw new Exception("Error updating password");

                }
                else
                {
                    message = "Password updated successfully";
                }
                return message;

            }catch(Exception e)
            {
                throw;
            }
        }

        public async Task<object> SendOtp(string userId)
        {
       
           // string baseUrl = "https://control.msg91.com/api/v5/flow/";
           
            try
            {
                Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um => um.Userid.Equals(userId));

                if (user == null)
                {
                    throw new UserNotFoundException("User Not Found");
                }
                _otpService.RemoveOtp(userId);
                string otp = GenerateRandomOtp();
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(_configuration.GetSection("sms:otp").Value);
                stringBuilder.Replace("[otp]",otp);
                string message = $"The Secret OTP for Mobile Verification is {otp}. SymBios";
                string baseUrl = "https://control.msg91.com/api/sendhttp.php?authkey=34660AsUDe8yW4604f2977P1&sender=SYMNGL&route=4&country=91&dev_mode=1&message=" + stringBuilder.ToString() + "&mobiles="+user.Mobilenumber;
                var options = new RestClientOptions(baseUrl);
                var client = new RestClient(options);
                var request = new RestRequest("");
                request.AddHeader("Content-Type", "application/JSON");
          
                var response = await client.PostAsync(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    _otpService.StoreOtp(userId, otp);
                    return "OTP send Successfully";
                }
                else
                {
                    throw new Exception("Error Sending SMS");
                }
          
            }
            catch(Exception E)
            {
                throw;
            }
           
        }

        public async Task<bool> SentSignInOtp(string mobile)
        {
            try
            {
                string concatenatedString = string.Empty;

                if(!(mobile.Length > 10))
                {
                    concatenatedString = "91" + mobile;
                }
                List<Usermaster> usermasters = await _context.Usermasters.Where(um=>um.Mobilenumber.Equals(mobile) || um.Mobilenumber.Equals(concatenatedString)).ToListAsync();

                if (usermasters.Count < 1)
                {
                    throw new UserNotFoundException($"Mobile Number Not Registered Or Mismatch Location");
                }

                _otpService.RemoveOtp(mobile);

                string otp = GenerateRandomOtp();
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(_configuration.GetSection("sms:otp").Value);
                stringBuilder.Replace("[otp]", otp);
                string message = $"The Secret OTP for Mobile Verification is {otp}. SymBios";
                //  string baseUrl = $"http://push.smsc.co.in/api/mt/SendSMS?APIKey=dfYnt584lkengrmalTpDxg&senderid=SYMNGL&channel=TRANS&DCS=0&flashsms=0&number=917627942943&text={message}&route=47&DLTTemplateId=1307165509934018916&PEID=1301158159607511340";
                string baseUrl = "https://control.msg91.com/api/sendhttp.php?authkey=34660AsUDe8yW4604f2977P1&sender=SYMNGL&route=4&country=91&dev_mode=1&message=" + stringBuilder.ToString() + "&mobiles=" + mobile;
                var options = new RestClientOptions(baseUrl);
                var client = new RestClient(options);
                var request = new RestRequest("");
                request.AddHeader("Content-Type", "application/JSON");

                var response = await client.PostAsync(request);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    _otpService.StoreOtp(mobile, otp);
                    return true;   
                }

                return false;
            }
            catch (Exception E)
            {
                throw;
            }
        }

        public async Task<string> SentOtpEmail(string userId)
        {
            try
            {
                Usermaster user = await _context.Usermasters.FirstOrDefaultAsync(um => um.Userid.Equals(userId));

                if (user == null)
                {
                    throw new UserNotFoundException("User Not Found");
                }

                _otpService.RemoveOtp(userId);

                if (string.IsNullOrEmpty(user.Emailid))
                {
                    throw new EmailNotFoundException("No Email Found");
                }

                string subject = "Login Otp";
                var otp = GenerateRandomOtp();

                string otpTemplatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "OTPEmailTemplate.html");

                string body = await File.ReadAllTextAsync(otpTemplatePath);

                body = body.Replace("{OTP}", otp).Replace("{TimeFrame}", "3");

               

                //string.Join(",", emails) use this if the email is in array;

                bool isMailSent = await _messagingUtility.SendPrimaryEmail(user.Emailid, body, subject);

                if (isMailSent)
                {
                    _otpService.StoreOtp(userId, otp);
                    return "Mail sent Successfully";
                }
                else
                {
                    throw new Exception();
                }

               
                
            } catch (Exception E) {
                throw;
            }
         
        }


     

        private string GenerateRandomOtp()
        {
            Random random = new Random();
           return random.Next(1000, 10000).ToString();
        }

        public async Task<List<UserAccountsDTO>> GetRegistedAccountIdByMobile(string mobile)
        {
            string mobileWithCode = "91" + mobile;
           
            List<string> userId = new List<string>();
            List<UserAccountsDTO> userAccounts = new List<UserAccountsDTO>();
            try
            {

                var usermasters = await _context.Usermasters.Where(um => um.Mobilenumber.Equals(mobile) || um.Mobilenumber.Equals(mobileWithCode))
                     .Select(u => new {UserId = u.Userid,IsPasswordCreated = u.PasswordCreated }).ToListAsync();
                if (usermasters.Count < 1)
                {
                    throw new DataNotFoundException($"No User Found for mobile number : {mobile}");
                }

                foreach (var user in usermasters)
                {

                    UserAccountsDTO accountsDTO = new UserAccountsDTO()
                    {
                        UserId = user.UserId,
                        IsPasswordCreated = user.IsPasswordCreated == null ? false : true
                    };

                    userAccounts.Add(accountsDTO);
                }

                return userAccounts;

            }
            catch(Exception e)
            {
                throw;
            }
        }

        public async Task<string> LoginWithOtp(SignInWithOtp signInWithOtp)
        {
            string token = string.Empty;
            try
            {

                Usermaster usermaster = await _context.Usermasters.Where(um=>um.Userid.Equals(signInWithOtp.UserId)).FirstOrDefaultAsync();

                if(usermaster == null)
                {
                    throw new UserNotFoundException($"No user found for user id : {signInWithOtp.UserId}");
                }

                token = CreateToken(usermaster);

                return token;

            }
            catch(Exception e)
            {
                throw e;
            }
        }

        public async Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.SubscriberLocation>> GetActiveLocations()
        {
            try
            {
                var locations = await _MULTILOCATIONSContext.SubscriberLocations.Where(s=>s.Status.Equals("A")).ToListAsync();
                return locations;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppVersion> FecthAppVersion()
        {
            try
            {
                var appVersion = await _MULTILOCATIONSContext.MobileAppVersions.OrderByDescending(m=>m.ReleaseDate).FirstOrDefaultAsync();
                return appVersion;             
            }
            catch (Exception e)
            {
                throw;
            }
        }
    }
}
