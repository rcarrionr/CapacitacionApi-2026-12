using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class InvoiceLineRequest
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; }
    }
}
