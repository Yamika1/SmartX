
using System.ComponentModel.DataAnnotations;

namespace WebApi_ProgPartone.Models
{
    public class UpdateStreamDeviceDTO
    {
        [Required]
        public string StreamDeviceId { get; set; } = "";

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, StringLength(100)]
        public string Zone { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Required]
        public string Device { get; set; } = "";

        [Required]
        public int Reading { get; set; }
    }
}
