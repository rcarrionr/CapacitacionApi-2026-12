using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class PaymentMethodRequest
    {
        [Required]
        [StringLength(60, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;
    }
}
