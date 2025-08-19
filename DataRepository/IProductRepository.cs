namespace DataRepository;

public interface IProductRepository
{
    public List<string> GetAllProducts();
    public void AddProduct(string name);
}
