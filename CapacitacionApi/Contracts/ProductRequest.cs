using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class ProductRequest
    {
        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal UnitPrice { get; set; }
    }
}
