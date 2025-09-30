namespace csharp_11.Interfaces.Store;

public interface IProduct<T>
{
    void add(T entity);
    void remove(T entity);
    void getAll(T entity);
}