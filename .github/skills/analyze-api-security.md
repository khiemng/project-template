# Skill: Analyze API Security

Goal:
Analyze API implementation for security vulnerabilities, insecure patterns, and broken authorization logic.

# Scope

Review:
- REST APIs
- Minimal APIs
- GraphQL APIs
- OpenIddict/OAuth endpoints
- Internal service APIs

# Analyze

## Authentication

- Missing authentication
- Weak authentication configuration
- Improper token validation
- Missing issuer validation
- Missing audience validation
- Insecure API key usage

## Authorization

- Missing authorization attributes
- Broken access control
- Privilege escalation
- IDOR vulnerabilities
- Missing resource ownership validation
- Tenant isolation issues

## Input Validation

- Missing validation
- SQL injection risks
- XSS risks
- Unsafe deserialization
- Injection vulnerabilities
- Dangerous file upload handling

## API Design

- Sensitive data exposure
- Overly verbose error messages
- Missing rate limiting
- Missing pagination
- Insecure defaults
- Improper HTTP methods

## Token Security

- JWT misuse
- Long-lived tokens
- Missing revocation strategy
- Insecure refresh token handling
- Token leakage risks

## Transport Security

- HTTP usage
- Missing HTTPS enforcement
- Weak CORS configuration
- Missing security headers

## Logging & Monitoring

- Sensitive data in logs
- Missing audit logging
- Missing security event logging

# Detect

- Broken authentication
- Broken authorization
- Excessive data exposure
- SSRF risks
- Open redirects
- Replay attack risks
- Mass assignment vulnerabilities

# Validate

- OWASP API Security Top 10
- OWASP ASVS
- Secure-by-default principles

# Output

1. Executive summary
2. Vulnerabilities found
3. Severity level
4. Exploitation scenario
5. Recommended mitigations
6. Secure implementation examples