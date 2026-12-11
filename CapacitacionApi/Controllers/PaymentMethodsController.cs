using CapacitacionApi.Contracts;
using CapacitacionApi.Models;
using CapacitacionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CapacitacionApi.Controllers
{
    [ApiController]
    [Route("api/payment-methods")]
    [Produces("application/json")]
    public class PaymentMethodsController(InvoicingStore store) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<PaymentMethod>> GetAll() => Ok(store.GetPaymentMethods());

        [HttpGet("{id:int}", Name = "GetPaymentMethodById")]
        public ActionResult<PaymentMethod> GetById(int id) => Ok(store.GetPaymentMethod(id));

        [HttpPost]
        public ActionResult<PaymentMethod> Create(PaymentMethodRequest request)
        {
            var method = store.AddPaymentMethod(request);
            return CreatedAtRoute("GetPaymentMethodById", new { id = method.Id }, method);
        }

        [HttpPut("{id:int}")]
        public ActionResult<PaymentMethod> Update(int id, PaymentMethodRequest request) =>
            Ok(store.UpdatePaymentMethod(id, request));

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            store.DeletePaymentMethod(id);
            return NoContent();
        }
    }
}
