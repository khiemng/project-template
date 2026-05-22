---
applyTo: "**/*test*, **/*spec*"
---

# Testing Standards

# General

- Write deterministic tests
- Avoid flaky tests
- Use Arrange-Act-Assert pattern

# Backend

- Use xUnit
- Use FluentAssertions
- Mock external dependencies
- Test business logic thoroughly

# Frontend

- Use Jest
- Test component behavior
- Avoid testing implementation details

# Integration Tests

- Test real API behavior
- Test authentication and authorization

# E2E

- Use Playwright
- Test critical business flows

# Coverage

- Minimum 80% coverage
- Prioritize critical logic