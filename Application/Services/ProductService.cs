using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    
    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        return ProductMapper.ToDtoList(await _productRepository.GetAllAsync());
    }

    public async Task<ProductDto> GetAsync(int id)
    {
        return ProductMapper.ToDto(await _productRepository.GetAsync(id));
    }

    public async Task AddAsync(CreateProductDto product)
    {
        await _productRepository.AddAsync(ProductMapper.CreateProductDtoToEntity(product));
    }

    public async Task UpdateAsync(UpdateProductDto product)
    {
        await _productRepository.UpdateAsync(ProductMapper.UpdateProductDtoToEntity(product));
    }

    public async Task DeleteAsync(int id)
    {
        await _productRepository.DeleteAsync(id);
    }
}