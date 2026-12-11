namespace CapacitacionApi.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int PaymentMethodId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaidOn { get; set; }
    }
}
