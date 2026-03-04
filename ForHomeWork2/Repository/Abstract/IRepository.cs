namespace ForHomeWork.Repository.Abstract
{
    public interface IRepository<T> where T : class
    {
        T? Get(int id);
        IEnumerable<T> GetAll();
        T Add(T obj);
        bool SaveChanges();
    }
}
