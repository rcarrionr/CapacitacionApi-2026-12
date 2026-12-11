using System.Collections.Concurrent;
using CapacitacionApi.Models;

namespace CapacitacionApi.Repositories
{
    // Almacenamiento en memoria: los datos se pierden al reiniciar la aplicación.
    public class InMemoryVisitorRepository : IVisitorRepository
    {
        private readonly ConcurrentDictionary<int, Visitor> _visitors = new();
        private int _lastId;

        public IReadOnlyList<Visitor> GetAll() =>
            _visitors.Values.OrderBy(visitor => visitor.Id).ToList();

        public Visitor? GetById(int id) =>
            _visitors.TryGetValue(id, out var visitor) ? visitor : null;

        public Visitor Add(VisitorRequest request)
        {
            var id = Interlocked.Increment(ref _lastId);
            var visitor = new Visitor
            {
                Id = id,
                FullName = request.FullName,
                DocumentNumber = request.DocumentNumber
            };
            _visitors[id] = visitor;
            return visitor;
        }

        public bool Update(int id, VisitorRequest request)
        {
            if (!_visitors.TryGetValue(id, out var visitor))
            {
                return false;
            }

            visitor.FullName = request.FullName;
            visitor.DocumentNumber = request.DocumentNumber;
            return true;
        }

        public bool Delete(int id) => _visitors.TryRemove(id, out _);
    }
}
