namespace DataRepository;

class Program
{
    static void Main(string[] args)
    {
        var productService = new ProductService(new InMemoryProductRepository());
        productService.Repository.AddProduct("Apples");
        Console.WriteLine("Products:");
        foreach (var product in productService.Repository.GetAllProducts())
        {
            Console.WriteLine(product);
        }
        productService.Repository = new SqlProductRepository();
        productService.Repository.AddProduct("Pears");
        Console.WriteLine("Products:");
        foreach (var product in productService.Repository.GetAllProducts())
        {
            Console.WriteLine(product);
        }
    }
}
