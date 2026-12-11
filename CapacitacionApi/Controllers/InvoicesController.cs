using CapacitacionApi.Contracts;
using CapacitacionApi.Models;
using CapacitacionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CapacitacionApi.Controllers
{
    [ApiController]
    [Route("api/invoices")]
    [Produces("application/json")]
    public class InvoicesController(InvoicingStore store) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<Invoice>> GetAll() => Ok(store.GetInvoices());

        [HttpGet("{id:int}", Name = "GetInvoiceById")]
        public ActionResult<Invoice> GetById(int id) => Ok(store.GetInvoice(id));

        [HttpPost]
        public ActionResult<Invoice> Create(InvoiceRequest request)
        {
            var invoice = store.CreateInvoice(request);
            return CreatedAtRoute("GetInvoiceById", new { id = invoice.Id }, invoice);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            store.DeleteInvoice(id);
            return NoContent();
        }

        [HttpPost("{id:int}/cancel")]
        public ActionResult<Invoice> Cancel(int id) => Ok(store.CancelInvoice(id));

        [HttpPost("{id:int}/lines")]
        public ActionResult<Invoice> AddLine(int id, InvoiceLineRequest request) =>
            Ok(store.AddLine(id, request));

        [HttpDelete("{id:int}/lines/{lineId:int}")]
        public ActionResult<Invoice> RemoveLine(int id, int lineId) =>
            Ok(store.RemoveLine(id, lineId));

        [HttpPost("{id:int}/payments")]
        public ActionResult<Invoice> AddPayment(int id, PaymentRequest request)
        {
            var invoice = store.AddPayment(id, request);
            return CreatedAtRoute("GetInvoiceById", new { id = invoice.Id }, invoice);
        }
    }
}
