using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    
    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }
    
    public async Task<List<ProductDto>> GetAllAsync()
    {
        return _mapper.Map<List<ProductDto>>(await _productRepository.GetAllAsync());
    }

    public async Task<ProductDto> GetAsync(int id)
    {
        return _mapper.Map<ProductDto>(await _productRepository.GetAsync(id));
    }

    public async Task AddAsync(CreateProductDto product)
    {
        await _productRepository.AddAsync(_mapper.Map<Product>(product));
    }

    public async Task UpdateAsync(UpdateProductDto product)
    {
        await _productRepository.UpdateAsync(_mapper.Map<Product>(product));
    }

    public async Task DeleteAsync(int id)
    {
        await _productRepository.DeleteAsync(id);
    }
}