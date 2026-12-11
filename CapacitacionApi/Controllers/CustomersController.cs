using CapacitacionApi.Contracts;
using CapacitacionApi.Models;
using CapacitacionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CapacitacionApi.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Produces("application/json")]
    public class CustomersController(InvoicingStore store) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<Customer>> GetAll() => Ok(store.GetCustomers());

        [HttpGet("{id:int}", Name = "GetCustomerById")]
        public ActionResult<Customer> GetById(int id) => Ok(store.GetCustomer(id));

        [HttpPost]
        public ActionResult<Customer> Create(CustomerRequest request)
        {
            var customer = store.AddCustomer(request);
            return CreatedAtRoute("GetCustomerById", new { id = customer.Id }, customer);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Customer> Update(int id, CustomerRequest request) =>
            Ok(store.UpdateCustomer(id, request));

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            store.DeleteCustomer(id);
            return NoContent();
        }
    }
}
