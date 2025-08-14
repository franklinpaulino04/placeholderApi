using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public class ProductMapper
{
    public static Product CreateProductDtoToEntity(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Price = dto.Price,
        };
    }
    
    public static ProductDto ToDto(Product entities)
    {
        return new ProductDto
        {
            Id = entities.Id,
            Name = entities.Name,
            Price = entities.Price,
        };
    }
    
    public static IEnumerable<ProductDto> ToDtoList(IEnumerable<Product> entities)
    {
        return entities.Select(ToDto).ToList();
    }
    
    public static Product UpdateProductDtoToEntity(UpdateProductDto dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Price = dto.Price,
        };
    }
}