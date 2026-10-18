
using System.ComponentModel.DataAnnotations;

namespace InteractiveDashboard.Models
{
    public class StreamDevice
    {
        public string Id { get; set; } = "";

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

        public bool IsOn { get; set; } = false;
    }
}
