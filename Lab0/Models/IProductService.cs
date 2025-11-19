namespace Lab0.Models;

public interface IProductService
{
    List<Product> GetProducts();
    void AddProduct(Product product);
    bool UpdateProduct(Product product);
    bool DeleteProductById(int id);
    Product? GetProductById(int id);
}