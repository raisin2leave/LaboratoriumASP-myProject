namespace Lab0.Models;

public class ProductMemoryService: IProductService
{
    private Dictionary<int, Product> _products = new(){
        { 1, new Product() {
            Id = 1, 
            Name = "Wireless Mouse", 
            Price = 150.99m, 
            Producer = "InputGear", 
            ProductionDate = new DateTime(2024, 08, 20),
            Priority = Priority.High,
            Description = "Ergonomic gaming mouse."
        } },
        { 2, new Product() {
            Id = 2, 
            Name = "USB-C Hub", 
            Price = 99.00m, 
            Producer = "ConnectPro", 
            ProductionDate = new DateTime(2025, 01, 10),
            Priority = Priority.Low,
            Description = "7-in-1 multi-port hub."
        } }
    };


    private int nextId = 2; 
    
    private readonly IDateTimeProvider _dateTimeProvider;
    public ProductMemoryService(IDateTimeProvider timeProvider)
    {
        _dateTimeProvider = timeProvider;
    }
    
    public List<Product> GetProducts()
    {
        return _products.Values.ToList();
    }

    public void AddProduct(Product product)
    {
        product.Id = ++nextId; 
        
        // Use the injected service to set the creation time
        product.Created = _dateTimeProvider.GetCurrentTime(); 
        
        _products.Add(product.Id, product);
    }
    
    public bool UpdateProduct(Product product)
    {
        if (_products.ContainsKey(product.Id))
        {
            _products[product.Id] = product;
            return true;
        }
        return false;
    }

    public bool DeleteProductById(int id)
    {
        if (_products.ContainsKey(id))
        {
            _products.Remove(id);
            return true;
        }
        return false;
    }

    public Product? GetProductById(int id)
    {
        if (_products.ContainsKey(id))
        {
            return _products[id];
        }
        return null;
    }
}