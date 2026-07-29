# MyApp Domain-Driven Design sample

This repository contains a sample Domain-Driven Design (DDD) solution using C#, EF Core, and MediatR. It includes:

- src/MyApp.Domain: domain model (entities, value objects, aggregate roots, domain events)
- src/MyApp.Infrastructure.Persistence: EF Core DbContext, repository, DI helper
- src/MyApp.Infrastructure.Messaging: MediatR domain event dispatcher
- src/MyApp.Infrastructure: combined infrastructure DI helper
- src/MyApp.Api: minimal API Program.cs wiring DI
- tests/MyApp.Domain.Tests: unit and integration tests (xUnit)

See README in each project for usage notes. This initial commit includes core files; generate EF migrations locally with dotnet-ef as needed.
