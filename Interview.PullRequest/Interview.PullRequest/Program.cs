using System;

namespace Interview.PullRequest;

class Program
{
    static void Main(string[] args)
    {
        IProductService service = new ProductService();
        Product product = service.BuildProduct();
        decimal price = service.CalculatePrice(product);
        Console.WriteLine("This product's price is ${0}", price);
    }
}
