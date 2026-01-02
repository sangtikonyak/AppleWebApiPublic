using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class ForgotPasswordDTO
    {
        [Required]
        public string userId { get; set; }

        [Required]
        public string NewPassword { get; set; }

        [ValidateNever]
        public bool IsPasswordCreated { get; set; }

    }
}
