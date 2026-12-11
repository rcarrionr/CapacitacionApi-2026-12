using System.ComponentModel.DataAnnotations;

namespace CapacitacionApi.Contracts
{
    public class InvoiceRequest
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        // Si no se envía, se usa la fecha actual.
        public DateOnly? IssueDate { get; set; }

        [Required]
        [MinLength(1)]
        public List<InvoiceLineRequest> Lines { get; set; } = new();
    }
}
