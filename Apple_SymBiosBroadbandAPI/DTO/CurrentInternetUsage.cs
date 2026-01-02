namespace SymBiosBroadbandAPI2.DTO
{
    public class CurrentInternetUsage
    {

        public string responsecode { get; set; } = string.Empty;
        public List<UsageDetailsDTO> responsemsg { get; set; }
    }
}
