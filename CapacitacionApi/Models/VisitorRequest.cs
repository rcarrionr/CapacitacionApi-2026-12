using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Models
{
    public class VisitorRequest
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 5)]
        public string DocumentNumber { get; set; } = string.Empty;
    }
}
