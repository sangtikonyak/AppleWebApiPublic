namespace SymBiosBroadbandAPI2.CustomExceptions
{
    public class EmailNotFoundException : Exception
    {
        public EmailNotFoundException(string message) : base(message) { }
    }
}
