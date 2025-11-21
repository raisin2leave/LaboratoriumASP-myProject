using Lab0.Models; 
using ProductData.Entities; 
using System.Linq;


namespace Lab0.Mappers;

public static class ProductMapper
{
    public static Product FromEntity(ProductEntity entity)
    {
        return new Product()
        {
            Id = entity.Id,
            Name = entity.Name,
            Price = entity.Price,
            Producer = entity.Producer,
            ProductionDate = entity.ProductionDate,
            Description = entity.Description,
            Priority = (Priority)entity.Priority, // Map int (DB) to Enum (Model)
            Created = entity.Created
        };
    }
    
    public static ProductEntity ToEntity(Product model)
    {
        return new ProductEntity()
        {
            Id = model.Id, 
            Name = model.Name!, 
            Price = model.Price,
            Producer = model.Producer!,
            ProductionDate = model.ProductionDate,
            Description = model.Description,
            Priority = (int)model.Priority, // Map Enum (Model) to int (DB)
            Created = model.Created
        };
    }
}