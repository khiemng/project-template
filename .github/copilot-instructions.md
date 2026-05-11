# Project Overview

This repository contains:
- Angular 18 microfrontend applications
- ASP.NET Core backend services
- Identity and authentication services
- Azure deployment infrastructure
- Shared UI and backend libraries

# Architecture Principles

- Use Clean Architecture
- Use Vertical Slice Architecture
- Domain-driven folder structure
- Prefer composition over inheritance
- Keep business logic isolated from infrastructure

# Backend Standards

- ASP.NET Core 9
- MediatR for CQRS
- FluentValidation for validation
- EF Core for database access
- Use async/await everywhere
- Use cancellation tokens
- Return ProblemDetails for errors
- Never expose EF entities directly

# Frontend Standards

- Angular 18 standalone components
- Use Signals when possible
- Use Boostrap 5 for styling
- Feature-based folder structure
- Smart/dumb component separation
- Avoid business logic in components

# Security

- Never hardcode secrets
- Use Azure Key Vault
- Validate all user input
- Use HTTPS only
- Follow OWASP guidelines

# Testing

- Backend: xUnit + FluentAssertions
- Frontend: Jest
- E2E: Playwright
- Minimum coverage: 80%

# DevOps

- Azure App Services
- Azure SQL
- GitHub Actions CI/CD
- Environment-based deployments

# Coding Rules

- Prefer readable code over clever code
- Add comments only when necessary
- Avoid duplicated logic
- Use meaningful names
- Keep methods small and focused

# Documentation

- Update docs when architecture changes
- Add README for every major module
- Document APIs with Swagger/OpenAPI