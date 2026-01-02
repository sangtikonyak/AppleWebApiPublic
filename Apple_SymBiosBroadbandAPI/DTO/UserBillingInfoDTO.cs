using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class UserBillingInfoDTO
    {
        [Required]
        public string? NewBillPlanId { get; set; }

        [Required]
        public string? OldBillPlanId { get; set;}

        [Required]
        public string? RequestedDate { get; set;}


    }
}
