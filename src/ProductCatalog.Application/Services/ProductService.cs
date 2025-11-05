using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return products.Select(MapToDto).ToArray();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var price = Money.FromDecimal(dto.Price, dto.Currency);
        var product = Product.Create(dto.Name, dto.Description, price);
        await _repository.AddAsync(product, cancellationToken).ConfigureAwait(false);
        return MapToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (existing is null)
        {
            return null;
        }

        var price = Money.FromDecimal(dto.Price, dto.Currency);
        existing.UpdateDetails(dto.Name, dto.Description, price);
        await _repository.UpdateAsync(existing, cancellationToken).ConfigureAwait(false);
        return MapToDto(existing);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price.Amount,
            product.Price.Currency,
            product.CreatedAt,
            product.UpdatedAt);
    }
}
