namespace CapacitacionApi.Models
{
    public class InvoiceLine
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        // Precio tomado del producto al momento de facturar.
        public decimal UnitPrice { get; set; }

        public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
    }
}
