using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SymBiosBroadbandAPI2.DTO
{
    public class RaiseServiceRequestDTO
    {

        [ValidateNever]

        public IFormFile? file { get; set; }

        [Required]

        public string? issue { get; set; } = string.Empty;

        [ValidateNever]

        public string? remarks { get; set; } =string.Empty;


        [ValidateNever]
        public string? filename { get; set; } = string.Empty ;

        [Required]
        public int? IssueId { get; set; } 
       
    }
}
