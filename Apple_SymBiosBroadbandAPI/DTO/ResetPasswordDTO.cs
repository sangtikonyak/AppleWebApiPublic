using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class ResetPasswordDTO
    {
        [Required]
        public string NewPassword { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

        [Required]
        public string ExistingPassword { get; set; }

    }
}
