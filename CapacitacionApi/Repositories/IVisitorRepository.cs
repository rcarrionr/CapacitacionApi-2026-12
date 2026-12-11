using CapacitacionApi.Models;

namespace CapacitacionApi.Repositories
{
    public interface IVisitorRepository
    {
        IReadOnlyList<Visitor> GetAll();

        Visitor? GetById(int id);

        Visitor Add(VisitorRequest request);

        bool Update(int id, VisitorRequest request);

        bool Delete(int id);
    }
}
