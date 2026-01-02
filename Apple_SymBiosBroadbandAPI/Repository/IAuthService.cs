using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;


namespace SymBiosBroadbandAPI2.Repository
{
    public interface IAuthService
    {

        Task<string> Login(LoginDTO userDTO);

        //Task<Systemusermaster> Register(UserDTO userDTO);

        Task<string> ResetPassword(ResetPasswordDTO resetPasswordDTO,string userId);

        Task<string> ForgotPassword(ForgotPasswordDTO forgotPasswordDTO);

        Task<object> SendOtp(string userId);

        Task<string> SentOtpEmail(string userId);

        Task<List<UserAccountsDTO>> GetRegistedAccountIdByMobile(string mobile);
        Task<bool> SentSignInOtp(string mobile);

        Task<string> LoginWithOtp(SignInWithOtp signInWithOtp);

        Task<List<SubscriberLocation>> GetActiveLocations();

        Task<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppVersion> FecthAppVersion();
        

    }
}
