namespace SymBiosBroadbandAPI2.CustomExceptions
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException(string message) : base (message) { }    
    }
}
