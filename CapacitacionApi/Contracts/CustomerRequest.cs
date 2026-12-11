using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class CustomerRequest
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 5)]
        public string TaxId { get; set; } = string.Empty;
    }
}
