namespace ProductCatalog.Application.DTOs;

public sealed record CreateProductDto(string Name, string Description, decimal Price, string Currency);
