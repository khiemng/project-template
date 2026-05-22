---
applyTo: "**/*"
---

# Security Standards

# Secrets

- Never hardcode secrets
- Use environment variables
- Use Azure Key Vault

# Authentication

- Use OAuth2/OIDC
- Validate tokens properly
- Use secure cookies

# Authorization

- Enforce least privilege
- Use role/policy-based authorization

# Input Validation

- Validate all user inputs
- Sanitize dangerous input
- Prevent SQL injection
- Prevent XSS

# Logging

- Never log secrets
- Never log passwords
- Never log tokens

# APIs

- Use HTTPS only
- Validate request origins
- Use secure headers

# Dependencies

- Avoid vulnerable packages
- Keep dependencies updated

# Frontend

- Avoid storing tokens in localStorage
- Prefer secure cookies