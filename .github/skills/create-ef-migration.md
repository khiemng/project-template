# Skill: Create EF Core Migration

Goal:
Safely create and apply EF Core migrations.

# Steps

1. Review entity changes
2. Generate migration
3. Review generated SQL
4. Validate indexes
5. Validate constraints
6. Apply migration locally
7. Test rollback

# Rules

- Never delete production data accidentally
- Review breaking changes carefully
- Validate foreign keys