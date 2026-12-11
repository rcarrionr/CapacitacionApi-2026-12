using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class PaymentRequest
    {
        [Range(1, int.MaxValue)]
        public int PaymentMethodId { get; set; }

        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal Amount { get; set; }
    }
}
