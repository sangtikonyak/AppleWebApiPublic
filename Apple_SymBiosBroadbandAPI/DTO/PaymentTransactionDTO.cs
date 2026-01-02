using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class PaymentTransactionDTO
    {
        [Key]
        public int? Id { get; set; }

        [ValidateNever]
        public string AccountNumber { get; set; }

        [ValidateNever]
        public string TransactionId { get; set; }  

        [Required]
        public string UserName { get; set; }

        [ValidateNever]
        public DateTime TransactionDate { get; set; }

        [ValidateNever]
        public string Orderid { get; set; }

        [ValidateNever]
        public string Status { get; set; }

        [Required]
        public string EmailId { get; set; }

        [Required]
        public string MobileNumber { get; set; }

        [Required]
        public double Amount { get; set; }

        [ValidateNever]
        public string Signature {  get; set; }  

        
    }
}
