namespace DataRepository;

public class ProductService(IProductRepository repository)
{
    public IProductRepository Repository = repository;
}
