namespace SymBiosBroadbandAPI2.Repository
{
    public interface IAdminService
    {

        public Task<string> AdminLogin(string username, string password);
    }
}
