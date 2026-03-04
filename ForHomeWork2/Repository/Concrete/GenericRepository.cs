using ForHomeWork.DataAccess;
using ForHomeWork.Repository.Abstract;
namespace ForHomeWork.Repository.Concrete
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly TrainOneToOneDbContext _context;
        public GenericRepository(TrainOneToOneDbContext context)
        {
            _context = context;
        }
        public T Add(T obj)
        {
            return _context.Set<T>().Add(obj).Entity;
        }
        public T? Get(int id)
        {
            return _context.Set<T>().Find(id);
        }
        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }
        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }
    }
}
