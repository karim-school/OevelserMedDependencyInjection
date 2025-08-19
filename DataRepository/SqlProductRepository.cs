namespace DataRepository;

public class SqlProductRepository : IProductRepository
{
    public List<string> GetAllProducts()
    {
        return [ "SELECT * FROM Products ORDER BY ProductName ASC" ];
    }

    public void AddProduct(string name)
    {
        Console.WriteLine($"INSERT INTO Products (ProductName) VALUES ('{name}')"); // NOT a secure SQL statement
    }
}
