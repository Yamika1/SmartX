using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi_ProgPartone.Models.Entities
{
    [Table("SensorReading")]
    public class SensorReading
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Device { get; set; } = string.Empty;
        [Required]
        public int Reading { get; set; }
        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}