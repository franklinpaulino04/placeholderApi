using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto> GetAsync(int id);
    Task AddAsync(CreateProductDto product);
    Task UpdateAsync(UpdateProductDto product);
    Task DeleteAsync(int id);
}