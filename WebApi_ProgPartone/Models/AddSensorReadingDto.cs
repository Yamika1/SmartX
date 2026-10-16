using System.ComponentModel.DataAnnotations;

namespace WebApi_ProgPartone.Models
{
    public class AddSensorReadingDto
    {
        [Required]
        public string Device { get; set; } 

        [Required]
        public int Reading { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}