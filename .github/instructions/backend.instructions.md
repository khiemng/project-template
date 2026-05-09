---
applyTo: "backend/**/*.cs"
---

# Backend Development Rules

You are working on ASP.NET Core backend services.

# Architecture

- Use Clean Architecture
- Use Vertical Slice Architecture
- Feature-based folder structure
- Keep domain isolated from infrastructure

# CQRS

- Use MediatR
- Separate Commands and Queries
- One handler per use case

# Validation

- Use FluentValidation
- Validate all requests
- Never trust client input

# Database

- Use EF Core
- Use AsNoTracking for queries
- Avoid N+1 queries
- Use migrations properly
- Never expose DbContext outside infrastructure layer

# API Rules

- Use REST conventions
- Use versioned APIs
- Return ProblemDetails on errors
- Use pagination for collections

# Logging

- Use structured logging
- Never log secrets
- Add correlation IDs

# Performance

- Use async/await
- Avoid blocking calls
- Minimize database round trips

# Security

- Validate authorization
- Use policy-based authorization
- Never trust JWT claims blindly

# Testing

- Add unit tests for handlers
- Add integration tests for APIs