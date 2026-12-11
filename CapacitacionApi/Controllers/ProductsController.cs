using CapacitacionApi.Contracts;
using CapacitacionApi.Models;
using CapacitacionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CapacitacionApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Produces("application/json")]
    public class ProductsController(InvoicingStore store) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<Product>> GetAll() => Ok(store.GetProducts());

        [HttpGet("{id:int}", Name = "GetProductById")]
        public ActionResult<Product> GetById(int id) => Ok(store.GetProduct(id));

        [HttpPost]
        public ActionResult<Product> Create(ProductRequest request)
        {
            var product = store.AddProduct(request);
            return CreatedAtRoute("GetProductById", new { id = product.Id }, product);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Product> Update(int id, ProductRequest request) =>
            Ok(store.UpdateProduct(id, request));

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            store.DeleteProduct(id);
            return NoContent();
        }
    }
}
