namespace CapacitacionApi.Models
{
    public class Invoice
    {
        public const decimal TaxRate = 0.15m;

        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateOnly IssueDate { get; set; }

        public bool IsCancelled { get; set; }

        public List<InvoiceLine> Lines { get; } = new();

        public List<Payment> Payments { get; } = new();

        public decimal Subtotal => Lines.Sum(line => line.LineTotal);

        public decimal Tax => Math.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);

        public decimal Total => Subtotal + Tax;

        public decimal PaidAmount => Payments.Sum(payment => payment.Amount);

        public decimal Balance => Total - PaidAmount;

        // Estado derivado de la anulación y de los pagos acumulados.
        public InvoiceStatus Status =>
            IsCancelled ? InvoiceStatus.Cancelled
            : PaidAmount == 0 ? InvoiceStatus.Pending
            : PaidAmount >= Total ? InvoiceStatus.Paid
            : InvoiceStatus.PartiallyPaid;
    }
}
