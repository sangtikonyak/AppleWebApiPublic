namespace SymBiosBroadbandAPI2.DBContextConfig
{
    public class ConnectionStringResolver
    {
        private readonly IConfiguration _configuration;

        public ConnectionStringResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string setConnectionString(string connectionString)
        {
            switch (connectionString)
            {
                case "DMP":
                    return _configuration.GetSection("ConnectionStrings:DMP").Value;
                case "KOH":
                    return _configuration.GetSection("ConnectionStrings:KOH").Value;
                case "MKG":
                    return _configuration.GetSection("ConnectionStrings:MKG").Value;
                default:
                    return _configuration.GetSection("ConnectionStrings:MULT").Value;
            }
        }
    }
}
