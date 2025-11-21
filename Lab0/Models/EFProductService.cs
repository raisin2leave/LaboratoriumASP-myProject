using Data;
using Lab0.Models;
using Lab0.Mappers;
using ProductData; 
using Microsoft.EntityFrameworkCore;

namespace Lab0.Models;

public class EFProductService : IProductService
{
    private readonly AppDbContext _context;

    public EFProductService(AppDbContext context)
    {
        _context = context;
    }

    // CREATE
    public void AddProduct(Product product)
    {
        var entity = ProductMapper.ToEntity(product);
        _context.Products.Add(entity);
        _context.SaveChanges();
        product.Id = entity.Id; 
    }
    
    public List<Product> GetProducts()
    {
        return _context.Products
                       .Select(e => ProductMapper.FromEntity(e))
                       .ToList();
    }
    
    public Product? GetProductById(int id)
    {
        var entity = _context.Products.Find(id);
        return entity != null ? ProductMapper.FromEntity(entity) : null;
    }
    
    public bool UpdateProduct(Product product)
    {
        var existingEntity = _context.Products.Find(product.Id);
        if (existingEntity == null)
        {
            return false;
        }
        
        _context.Entry(existingEntity).CurrentValues.SetValues(ProductMapper.ToEntity(product));
        _context.SaveChanges();
        return true;
    }
    
    public bool DeleteProductById(int id)
    {
        var find = _context.Products.Find(id);
        if (find != null)
        {
            _context.Products.Remove(find);
            _context.SaveChanges();
            return true;
        }
        return false;
    }
}