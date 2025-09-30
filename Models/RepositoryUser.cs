using csharp_11.Interfaces;

namespace csharp_11.Models;

public class RepositoryUser : IRepository<User>
{
    private List<User> users = new List<User>();

    public void add(User entity)
    {
        users.Add(entity);
        Console.WriteLine($"Usuario agregado: {entity.Name}");
    }

    public IEnumerable<User> getAll()
    {
        return users;
    }
}