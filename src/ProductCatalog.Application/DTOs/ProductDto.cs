namespace ProductCatalog.Application.DTOs;

public sealed record ProductDto(Guid Id, string Name, string Description, decimal Price, string Currency, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
