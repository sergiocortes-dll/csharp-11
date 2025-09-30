namespace csharp_11.Interfaces;

public interface IRepository<T>
{
    void add(T entity);
    IEnumerable<T> getAll();
    
}