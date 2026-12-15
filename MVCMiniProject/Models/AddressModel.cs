using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCMiniProject.Models
{
    public class AddressModel
    {
        [Required]
        [Display(Name = "Street Address")]
        public string StreetAddress { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string State { get; set; }
        [Required]
        [Display(Name = "Zip Code")]
        [StringLength(4, MinimumLength = 4)] // valid zip code for austria
        public string ZipCode { get; set; }
    }
}
