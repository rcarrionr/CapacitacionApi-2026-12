using CapacitacionApi.Models;
using CapacitacionApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CapacitacionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class VisitorsController(IVisitorRepository repository) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<Visitor>> GetAll() => Ok(repository.GetAll());

        [HttpGet("{id:int}", Name = "GetVisitorById")]
        public ActionResult<Visitor> GetById(int id)
        {
            var visitor = repository.GetById(id);
            return visitor is null ? NotFound() : Ok(visitor);
        }

        [HttpPost]
        public ActionResult<Visitor> Create(VisitorRequest request)
        {
            var visitor = repository.Add(request);
            return CreatedAtRoute("GetVisitorById", new { id = visitor.Id }, visitor);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, VisitorRequest request) =>
            repository.Update(id, request) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id) =>
            repository.Delete(id) ? NoContent() : NotFound();
    }
}
