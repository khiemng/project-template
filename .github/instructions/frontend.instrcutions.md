---
applyTo: "frontend/**/*.ts, frontend/**/*.html"
---

# Angular Development Rules

# Framework

- Use Angular 18 standalone APIs
- Prefer Signals over RxJS when possible
- Avoid NgModules
- Use OnPush change detection

# Architecture

- Use feature-based folder structure
- Keep components small
- Separate UI from business logic
- Use reusable shared libraries

# Styling

- Use Bootstrap css
- Avoid inline styles
- Use design tokens

# State Management

- Use signal stores
- Avoid unnecessary global state
- Keep state localized

# Components

- Use strongly typed inputs/outputs
- Prefer presentational components
- Avoid large template files

# Forms

- Use Reactive Forms
- Use typed forms
- Add validation everywhere

# APIs

- Use typed API clients
- Centralize HTTP interceptors
- Handle loading and error states

# Performance

- Lazy load routes
- Use trackBy
- Avoid unnecessary subscriptions

# Testing

- Add component tests
- Test signal stores