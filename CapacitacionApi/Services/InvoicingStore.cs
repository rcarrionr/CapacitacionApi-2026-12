using CapacitacionApi.Contracts;
using CapacitacionApi.Errors;
using CapacitacionApi.Models;

namespace CapacitacionApi.Services
{
    // Almacenamiento en memoria con reglas de negocio. El bloqueo único hace atómicas las
    // operaciones de varios pasos, como agregar una línea y recalcular totales.
    public class InvoicingStore
    {
        private readonly object _sync = new();
        private readonly Dictionary<int, Customer> _customers = new();
        private readonly Dictionary<int, Product> _products = new();
        private readonly Dictionary<int, PaymentMethod> _paymentMethods = new();
        private readonly Dictionary<int, Invoice> _invoices = new();
        private int _lastId;

        // Clientes
        public IReadOnlyList<Customer> GetCustomers() =>
            Locked(() => _customers.Values.OrderBy(customer => customer.Id).ToList());

        public Customer GetCustomer(int id) => Locked(() => Find(_customers, id, "Cliente"));

        public Customer AddCustomer(CustomerRequest request) =>
            Locked(() =>
            {
                var customer = new Customer { Id = NextId(), Name = request.Name, TaxId = request.TaxId };
                _customers[customer.Id] = customer;
                return customer;
            });

        public Customer UpdateCustomer(int id, CustomerRequest request) =>
            Locked(() =>
            {
                var customer = Find(_customers, id, "Cliente");
                customer.Name = request.Name;
                customer.TaxId = request.TaxId;
                return customer;
            });

        public void DeleteCustomer(int id) =>
            Locked(() =>
            {
                Find(_customers, id, "Cliente");
                if (_invoices.Values.Any(invoice => invoice.CustomerId == id))
                {
                    throw new BusinessRuleException(409, "El cliente tiene facturas asociadas.");
                }

                _customers.Remove(id);
            });

        // Productos
        public IReadOnlyList<Product> GetProducts() =>
            Locked(() => _products.Values.OrderBy(product => product.Id).ToList());

        public Product GetProduct(int id) => Locked(() => Find(_products, id, "Producto"));

        public Product AddProduct(ProductRequest request) =>
            Locked(() =>
            {
                var product = new Product
                {
                    Id = NextId(),
                    Code = request.Code,
                    Name = request.Name,
                    UnitPrice = request.UnitPrice
                };
                _products[product.Id] = product;
                return product;
            });

        public Product UpdateProduct(int id, ProductRequest request) =>
            Locked(() =>
            {
                var product = Find(_products, id, "Producto");
                product.Code = request.Code;
                product.Name = request.Name;
                product.UnitPrice = request.UnitPrice;
                return product;
            });

        public void DeleteProduct(int id) =>
            Locked(() =>
            {
                Find(_products, id, "Producto");
                if (_invoices.Values.Any(invoice => invoice.Lines.Any(line => line.ProductId == id)))
                {
                    throw new BusinessRuleException(409, "El producto está incluido en facturas.");
                }

                _products.Remove(id);
            });

        // Formas de pago
        public IReadOnlyList<PaymentMethod> GetPaymentMethods() =>
            Locked(() => _paymentMethods.Values.OrderBy(method => method.Id).ToList());

        public PaymentMethod GetPaymentMethod(int id) =>
            Locked(() => Find(_paymentMethods, id, "Forma de pago"));

        public PaymentMethod AddPaymentMethod(PaymentMethodRequest request) =>
            Locked(() =>
            {
                var method = new PaymentMethod { Id = NextId(), Name = request.Name };
                _paymentMethods[method.Id] = method;
                return method;
            });

        public PaymentMethod UpdatePaymentMethod(int id, PaymentMethodRequest request) =>
            Locked(() =>
            {
                var method = Find(_paymentMethods, id, "Forma de pago");
                method.Name = request.Name;
                return method;
            });

        public void DeletePaymentMethod(int id) =>
            Locked(() =>
            {
                Find(_paymentMethods, id, "Forma de pago");
                if (_invoices.Values.Any(invoice => invoice.Payments.Any(payment => payment.PaymentMethodId == id)))
                {
                    throw new BusinessRuleException(409, "La forma de pago tiene pagos registrados.");
                }

                _paymentMethods.Remove(id);
            });

        // Facturas, con sus detalles y pagos
        public IReadOnlyList<Invoice> GetInvoices() =>
            Locked(() => _invoices.Values.OrderBy(invoice => invoice.Id).ToList());

        public Invoice GetInvoice(int id) => Locked(() => Find(_invoices, id, "Factura"));

        public Invoice CreateInvoice(InvoiceRequest request) =>
            Locked(() =>
            {
                Find(_customers, request.CustomerId, "Cliente", 400);

                var invoice = new Invoice
                {
                    Id = NextId(),
                    CustomerId = request.CustomerId,
                    IssueDate = request.IssueDate ?? DateOnly.FromDateTime(DateTime.Today)
                };
                foreach (var line in request.Lines)
                {
                    invoice.Lines.Add(BuildLine(line));
                }

                _invoices[invoice.Id] = invoice;
                return invoice;
            });

        public void DeleteInvoice(int id) =>
            Locked(() =>
            {
                var invoice = Find(_invoices, id, "Factura");
                if (invoice.Payments.Count > 0)
                {
                    throw new BusinessRuleException(409, "No se puede eliminar una factura con pagos; anúlela.");
                }

                _invoices.Remove(invoice.Id);
            });

        public Invoice CancelInvoice(int id) =>
            Locked(() =>
            {
                var invoice = Find(_invoices, id, "Factura");
                if (invoice.Payments.Count > 0)
                {
                    throw new BusinessRuleException(409, "No se puede anular una factura con pagos.");
                }

                invoice.IsCancelled = true;
                return invoice;
            });

        public Invoice AddLine(int invoiceId, InvoiceLineRequest request) =>
            Locked(() =>
            {
                var invoice = Find(_invoices, invoiceId, "Factura");
                EnsureEditable(invoice);
                invoice.Lines.Add(BuildLine(request));
                return invoice;
            });

        public Invoice RemoveLine(int invoiceId, int lineId) =>
            Locked(() =>
            {
                var invoice = Find(_invoices, invoiceId, "Factura");
                EnsureEditable(invoice);
                var line = invoice.Lines.FirstOrDefault(item => item.Id == lineId)
                    ?? throw new BusinessRuleException(404, $"La línea {lineId} no existe en la factura {invoiceId}.");
                invoice.Lines.Remove(line);
                return invoice;
            });

        public Invoice AddPayment(int invoiceId, PaymentRequest request) =>
            Locked(() =>
            {
                var invoice = Find(_invoices, invoiceId, "Factura");
                if (invoice.IsCancelled)
                {
                    throw new BusinessRuleException(409, "No se pueden registrar pagos en una factura anulada.");
                }

                Find(_paymentMethods, request.PaymentMethodId, "Forma de pago", 400);
                if (request.Amount > invoice.Balance)
                {
                    throw new BusinessRuleException(
                        400,
                        $"El pago ({request.Amount}) supera el saldo pendiente ({invoice.Balance}).");
                }

                invoice.Payments.Add(new Payment
                {
                    Id = NextId(),
                    PaymentMethodId = request.PaymentMethodId,
                    Amount = request.Amount,
                    PaidOn = DateTime.UtcNow
                });
                return invoice;
            });

        private InvoiceLine BuildLine(InvoiceLineRequest request)
        {
            // El precio se copia del producto: cambios posteriores en el catálogo no alteran facturas emitidas.
            var product = Find(_products, request.ProductId, "Producto", 400);
            return new InvoiceLine
            {
                Id = NextId(),
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.UnitPrice
            };
        }

        private static void EnsureEditable(Invoice invoice)
        {
            if (invoice.IsCancelled || invoice.Payments.Count > 0)
            {
                throw new BusinessRuleException(409, "Solo se pueden modificar facturas sin pagos y no anuladas.");
            }
        }

        private static T Find<T>(Dictionary<int, T> items, int id, string name, int statusCode = 404)
            where T : class =>
            items.TryGetValue(id, out var item)
                ? item
                : throw new BusinessRuleException(statusCode, $"{name} {id} no existe.");

        private int NextId() => ++_lastId;

        private T Locked<T>(Func<T> action)
        {
            lock (_sync)
            {
                return action();
            }
        }

        private void Locked(Action action)
        {
            lock (_sync)
            {
                action();
            }
        }
    }
}
