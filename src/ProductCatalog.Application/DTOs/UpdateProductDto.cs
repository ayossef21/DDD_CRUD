namespace ProductCatalog.Application.DTOs;

public sealed record UpdateProductDto(string Name, string Description, decimal Price, string Currency);
