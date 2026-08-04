Here's the improved README.md file incorporating the new content while maintaining the existing structure and information:

# Project Title

## Description
A brief description of the project, its purpose, and its main features.

## Installation
Instructions on how to install and set up the project.

## Usage
Examples and instructions on how to use the project effectively.

### Email Outbox Worker
Transactional emails are now queued into the database outbox and delivered by the `IdentityAdmin.EmailWorker` background service.

Before running the full stack locally:
- apply the latest EF Core migrations so the `OutboxMessages` table exists
- start the API together with the email worker, preferably via `IdentityAdmin.AppHost`

The API no longer sends create-user or reset-password emails inline during the HTTP request.

## Configuration

### Seed Data
The default admin account is configured through the `SeedData` section in `appsettings.json` and can be overridden by environment variables or Azure Key Vault.

Required keys:
- `SeedData:DefaultAdmin:UserName`
- `SeedData:DefaultAdmin:Email`
- `SeedData:DefaultAdmin:FirstName`
- `SeedData:DefaultAdmin:LastName`
- `SeedData:DefaultAdmin:AuthenticationType`
- `SeedData:DefaultAdmin:Password`
- `SeedData:DefaultAdmin:Roles`

The password must never be hardcoded in source code.

## Contributing
Guidelines for contributing to the project.

## License
Information about the project's license.

This version maintains the original structure while seamlessly integrating the new configuration section.