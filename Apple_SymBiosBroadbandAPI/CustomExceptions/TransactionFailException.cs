namespace SymBiosBroadbandAPI2.CustomExceptions
{
    public class TransactionFailException : Exception
    {
        public TransactionFailException(string message) :  base(message) { }
    }
}
