using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class PushNotificationRequest
    {

        [Required]
        public string Title { get; set; }

        [Required]
        public string Body { get; set; }

        [ValidateNever]
        public Dictionary<string,string>? Data { get; set; }

        [ValidateNever]
        public IEnumerable<string>? Location { get; set; }
    }
}
