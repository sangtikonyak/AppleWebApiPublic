namespace SymBiosBroadbandAPI2.DTO
{
    public class TransactionUpdateResponse
    {

        public List<BillPaymentRecieptDTO> billPaymentReciepts;

        public string? message {  get; set; } = string.Empty;
    }
}
