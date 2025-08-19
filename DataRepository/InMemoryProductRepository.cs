namespace DataRepository;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<string> _products = [];
    
    public List<string> GetAllProducts()
    {
        return [.._products]; // Return copy
    }

    public void AddProduct(string name)
    {
        _products.Add(name);
    }
}
