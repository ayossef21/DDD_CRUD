using System;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Entities;

public class Product
{
    private Product(Guid id, string name, string description, Money price)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Money Price { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static Product Create(string name, string description, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty", nameof(name));
        }

        return new Product(Guid.NewGuid(), name.Trim(), description?.Trim() ?? string.Empty, price);
    }

    public void UpdateDetails(string name, string description, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty", nameof(name));
        }

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
