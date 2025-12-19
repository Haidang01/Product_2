# HD Product Management - WebReact

Modern React web application for HD Product Management System built with the latest technologies and best practices.

## 🚀 Tech Stack

### Core
- **React 18.3.1** - Latest React with concurrent features
- **TypeScript 5.7.2** - Type safety and developer experience
- **Vite 6.0.3** - Fast build tool and dev server

### UI Framework
- **Material-UI (MUI) 6.1.8** - Modern React UI components
- **Styled Components 6.1.13** - CSS-in-JS styling
- **Framer Motion 11.12.0** - Smooth animations

### State Management
- **Zustand 5.0.1** - Lightweight state management
- **TanStack React Query 5.62.7** - Server state management
- **Jotai 2.10.3** - Atomic state management
- **Valtio 2.1.2** - Proxy-based state

### Routing & Navigation
- **React Router DOM 7.0.0** - Client-side routing

### Data Fetching & API
- **Axios 1.7.8** - HTTP client
- **TanStack React Query** - Data fetching and caching

### Forms & Validation
- **React Hook Form 7.54.2** - Performant forms
- **Zod 3.24.1** - Schema validation
- **@hookform/resolvers 3.9.1** - Form validation resolvers

### Internationalization
- **i18next 24.0.5** - Internationalization framework
- **react-i18next 15.1.3** - React integration

### Development Tools
- **ESLint 9.17.0** - Code linting
- **Prettier 3.4.2** - Code formatting
- **TypeScript ESLint 8.19.0** - TypeScript linting
- **Husky 9.1.7** - Git hooks
- **Lint-staged 15.2.11** - Run linters on staged files

### Testing
- **Vitest 2.1.8** - Fast unit testing
- **@testing-library/react 16.1.0** - React testing utilities
- **@testing-library/jest-dom 6.6.3** - Custom Jest matchers
- **Playwright 1.49.1** - E2E testing

### Build & Performance
- **Vite PWA Plugin** - Progressive Web App features
- **Compression** - Gzip and Brotli compression
- **Bundle Analyzer** - Bundle size analysis

## 🏗️ Project Structure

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

## 🚦 Getting Started

### Prerequisites
- Node.js >= 20.0.0
- npm >= 10.0.0 or pnpm >= 9.0.0

### Installation

1. Clone the repository
```bash
git clone <repository-url>
cd WebReact
```

2. Install dependencies
```bash
npm install
# or
pnpm install
```

3. Copy environment variables
```bash
cp .env.example .env.development
```

4. Start development server
```bash
npm run dev
# or
pnpm dev
```

## 📜 Available Scripts

### Development
- `npm run dev` - Start development server
- `npm run host` - Start development server with network access

### Building
- `npm run build` - Build for production
- `npm run build:analyze` - Build and analyze bundle size
- `npm run preview` - Preview production build

### Code Quality
- `npm run lint` - Run ESLint
- `npm run lint:fix` - Fix ESLint errors
- `npm run format` - Format code with Prettier
- `npm run format:check` - Check code formatting
- `npm run type-check` - Run TypeScript type checking

### Testing
- `npm run test` - Run unit tests
- `npm run test:watch` - Run tests in watch mode
- `npm run test:ui` - Run tests with UI
- `npm run test:coverage` - Run tests with coverage
- `npm run test:e2e` - Run E2E tests
- `npm run test:e2e:ui` - Run E2E tests with UI

### Development Tools
- `npm run storybook` - Start Storybook
- `npm run build-storybook` - Build Storybook
- `npm run commit` - Commit with Commitizen

## 🔧 Configuration

### Environment Variables
See `.env.example` for all available environment variables.

### Path Aliases
- `@/` - `./src/`
- `@app/` - `./src/app/`
- `@shared/` - `./src/shared/`
- `@features/` - `./src/features/`

## 🎨 Features

### Core Features
- ✅ Modern React 18 with TypeScript
- ✅ Feature-first architecture
- ✅ Lazy loading and code splitting
- ✅ Progressive Web App (PWA)
- ✅ Internationalization (i18n)
- ✅ Dark/Light theme support
- ✅ Responsive design
- ✅ Error boundaries
- ✅ Performance monitoring

### Development Features
- ✅ Hot Module Replacement (HMR)
- ✅ Auto-import for React hooks
- ✅ ESLint + Prettier configuration
- ✅ Husky git hooks
- ✅ Commitizen for conventional commits
- ✅ Bundle analysis
- ✅ Test coverage reports

### Performance Features
- ✅ Code splitting by routes and features
- ✅ Tree shaking
- ✅ Gzip/Brotli compression
- ✅ Image optimization
- ✅ Service worker caching

## 🧪 Testing Strategy

### Unit Testing
- **Vitest** for fast unit testing
- **Testing Library** for component testing
- **MSW** for API mocking

### E2E Testing
- **Playwright** for cross-browser testing
- **Visual regression testing**
- **Accessibility testing**

### Coverage
- Minimum 80% coverage required
- Automated coverage reports
- Coverage badges in CI/CD

## 🚀 Deployment

### Build
```bash
npm run build
```

### Environment-specific builds
```bash
# Development
npm run build -- --mode development

# Production
npm run build -- --mode production
```

## 🤝 Contributing

1. Follow conventional commits
2. Run tests before submitting PR
3. Ensure code coverage meets requirements
4. Update documentation as needed

## 📝 License

This project is proprietary software for HD Product Management System.

## 🔗 Links

- [Vite Documentation](https://vitejs.dev/)
- [React Documentation](https://react.dev/)
- [Material-UI Documentation](https://mui.com/)
- [TanStack Query Documentation](https://tanstack.com/query/)
- [Zustand Documentation](https://zustand-demo.pmnd.rs/)
