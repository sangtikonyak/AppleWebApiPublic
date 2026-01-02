using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class LoginDTO
    {

        [Required]
        public string location { get; set; }   
        [Required]
        public string Userid { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
