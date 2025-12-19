# Contributing to HD Product Management

Thank you for your interest in contributing to HD Product Management! This document provides guidelines and instructions for contributing to the project.

## Development Setup

### Prerequisites
- Node.js >= 20.0.0
- npm >= 10.0.0 or pnpm >= 9.0.0
- Git

### Getting Started

1. Clone the repository
```bash
git clone <repository-url>
cd WebReact
```

2. Install dependencies
```bash
npm install --legacy-peer-deps
```

3. Copy environment variables
```bash
cp .env.example .env.development
```

4. Start development server
```bash
npm run dev
```

## Development Workflow

### Branch Naming
- `feature/feature-name` - New features
- `fix/bug-description` - Bug fixes
- `docs/documentation-update` - Documentation updates
- `refactor/code-improvement` - Code refactoring
- `test/test-improvement` - Test improvements

### Commit Messages
We use [Conventional Commits](https://www.conventionalcommits.org/) specification:

```
type(scope): description

[optional body]

[optional footer]
```

Types:
- `feat` - New feature
- `fix` - Bug fix
- `docs` - Documentation
- `style` - Code style changes
- `refactor` - Code refactoring
- `perf` - Performance improvements
- `test` - Tests
- `build` - Build system changes
- `ci` - CI configuration
- `chore` - Maintenance tasks

Examples:
```bash
feat(auth): add user authentication
fix(api): resolve data fetching issue
docs(readme): update installation instructions
```

### Code Style

#### TypeScript
- Use TypeScript for all new code
- Define proper types and interfaces
- Avoid `any` type when possible
- Use strict mode configurations

#### React
- Use functional components with hooks
- Follow React best practices
- Use proper prop types
- Implement error boundaries where needed

#### Styling
- Use Material-UI components when available
- Follow design system guidelines
- Use styled-components for custom styling
- Ensure responsive design

### Testing

#### Unit Tests
```bash
npm run test
npm run test:watch
npm run test:coverage
```

#### E2E Tests
```bash
npm run test:e2e
npm run test:e2e:ui
```

#### Test Guidelines
- Write tests for all new features
- Maintain minimum 80% coverage
- Use descriptive test names
- Test both happy path and edge cases

### Code Quality

#### Linting
```bash
npm run lint
npm run lint:fix
```

#### Formatting
```bash
npm run format
npm run format:check
```

#### Type Checking
```bash
npm run type-check
```

### Pre-commit Hooks
The project uses Husky for git hooks:
- `pre-commit` - Runs lint-staged (linting and formatting)
- `commit-msg` - Validates commit message format

## Project Structure

```
src/
├── app/                    # Application configuration
│   ├── providers/         # Context providers
│   ├── router/           # Routing configuration
│   └── store/            # Global stores
├── features/             # Feature-based modules
│   ├── auth/            # Authentication
│   ├── dashboard/       # Dashboard
│   └── master/          # Master data
└── shared/              # Shared resources
    ├── components/      # Reusable components
    ├── hooks/          # Custom hooks
    ├── lib/            # Third-party configurations
    ├── types/          # TypeScript types
    └── utils/          # Utility functions
```

## Feature Development

### Creating a New Feature

1. Create feature directory
```bash
mkdir src/features/new-feature
```

2. Create feature structure
```
src/features/new-feature/
├── components/          # Feature-specific components
├── hooks/              # Feature-specific hooks
├── services/           # API services
├── types/              # TypeScript types
├── utils/              # Feature utilities
├── routes/             # Route definitions
└── index.ts            # Feature exports
```

3. Add route configuration
4. Update main router
5. Add tests
6. Update documentation

### Component Development

#### Component Structure
```typescript
// Component.tsx
import { FC } from 'react'
import { ComponentProps } from './types'

export const Component: FC<ComponentProps> = ({ prop1, prop2 }) => {
  return (
    <div>
      {/* Component JSX */}
    </div>
  )
}

// types.ts
export interface ComponentProps {
  prop1: string
  prop2?: number
}

// index.ts
export { Component } from './Component'
export type { ComponentProps } from './types'
```

#### Storybook Stories
```typescript
// Component.stories.tsx
import type { Meta, StoryObj } from '@storybook/react'
import { Component } from './Component'

const meta: Meta<typeof Component> = {
  title: 'Components/Component',
  component: Component,
  parameters: {
    layout: 'centered',
  },
}

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {
  args: {
    prop1: 'example',
  },
}
```

## API Integration

### Service Layer
```typescript
// services/api.ts
import { apiClient } from '@shared/lib/axios'
import { User, CreateUserRequest } from './types'

export const userService = {
  getUsers: (): Promise<User[]> =>
    apiClient.get('/users').then(res => res.data),
    
  createUser: (data: CreateUserRequest): Promise<User> =>
    apiClient.post('/users', data).then(res => res.data),
}
```

### React Query Integration
```typescript
// hooks/useUsers.ts
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { userService } from '../services'

export const useUsers = () => {
  return useQuery({
    queryKey: ['users'],
    queryFn: userService.getUsers,
  })
}

export const useCreateUser = () => {
  const queryClient = useQueryClient()
  
  return useMutation({
    mutationFn: userService.createUser,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['users'] })
    },
  })
}
```

## Performance Guidelines

### Code Splitting
- Use React.lazy for route-based splitting
- Implement component-level splitting for large components
- Use dynamic imports for heavy libraries

### Optimization
- Use React.memo for expensive components
- Implement proper dependency arrays in hooks
- Avoid unnecessary re-renders
- Use useMemo and useCallback appropriately

### Bundle Analysis
```bash
npm run build:analyze
```

## Accessibility

- Follow WCAG 2.1 guidelines
- Use semantic HTML elements
- Provide proper ARIA labels
- Ensure keyboard navigation
- Test with screen readers
- Maintain proper color contrast

## Internationalization

### Adding New Translations
1. Add keys to locale files
```json
// src/shared/lib/i18n/locales/en/common.json
{
  "welcome": "Welcome",
  "login": "Login"
}
```

2. Use in components
```typescript
import { useTranslation } from 'react-i18next'

const Component = () => {
  const { t } = useTranslation('common')
  
  return <h1>{t('welcome')}</h1>
}
```

## Deployment

### Build Process
```bash
npm run build
```

### Environment Configuration
- Development: `.env.development`
- Production: `.env.production`

### CI/CD Pipeline
- Automated testing on pull requests
- Build verification
- Deployment to staging/production

## Getting Help

- Check existing documentation
- Search through issues
- Ask questions in team chat
- Create detailed bug reports
- Provide reproduction steps

## Code Review Process

1. Create feature branch
2. Implement changes with tests
3. Run quality checks locally
4. Create pull request
5. Address review feedback
6. Merge after approval

### Pull Request Guidelines
- Provide clear description
- Include screenshots for UI changes
- Reference related issues
- Ensure all checks pass
- Keep changes focused and atomic

Thank you for contributing to HD Product Management!
