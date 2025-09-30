using csharp_11.Interfaces.Store;

namespace csharp_11.Models.Store;

public class repositoryProduct : IProduct<Product>
{
    public List<Product> products { get; set; }
    
    public void add(Product entity)
    {
        throw new NotImplementedException();
    }

    public void remove(Product entity)
    {
        throw new NotImplementedException();
    }

    public void getAll(Product entity)
    {
        throw new NotImplementedException();
    }
}