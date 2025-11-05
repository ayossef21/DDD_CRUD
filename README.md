# Product Catalog DDD CRUD Sample

This repository contains a simple .NET 8 Web API that demonstrates how to structure an e-commerce "Product" module using Domain-Driven Design (DDD) principles. The solution is organised into distinct projects for the API, Application, Domain, and Infrastructure layers and provides a CRUD workflow backed by an in-memory repository.

## Solution structure

- `ProductCatalog.Api` &mdash; ASP.NET Core Web API project exposing REST endpoints for product management.
- `ProductCatalog.Application` &mdash; Application layer orchestrating use cases and exposing DTOs.
- `ProductCatalog.Domain` &mdash; Core domain model including the `Product` aggregate and supporting value objects and repository contracts.
- `ProductCatalog.Infrastructure` &mdash; Infrastructure layer providing an in-memory implementation of the domain repository and dependency injection helpers.

## Running locally

> **Note**: .NET SDK is required to build and run the solution.

```bash
dotnet restore
dotnet build
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

The API will expose the following endpoints under `/api/products`:

- `GET /api/products` &mdash; Retrieve all products.
- `GET /api/products/{id}` &mdash; Retrieve a product by identifier.
- `POST /api/products` &mdash; Create a product.
- `PUT /api/products/{id}` &mdash; Update a product.
- `DELETE /api/products/{id}` &mdash; Remove a product.

Swagger UI is enabled when running in the Development environment for easy exploration of the endpoints.
