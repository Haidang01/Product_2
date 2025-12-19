# Architecture Documentation

## Overview

HD Product Management WebReact is built using a modern, scalable architecture that emphasizes maintainability, performance, and developer experience.

## Architecture Principles

### 1. Feature-First Architecture
- Code is organized by features rather than technical layers
- Each feature is self-contained with its own components, hooks, services, and types
- Promotes better code organization and team collaboration

### 2. Separation of Concerns
- **App Layer**: Application-wide configuration, providers, routing
- **Features Layer**: Business logic organized by domain
- **Shared Layer**: Reusable components, utilities, and configurations

### 3. Dependency Direction
```
Features → Shared
App → Features + Shared
```

## Directory Structure

```
src/
├── app/                    # Application layer
│   ├── providers/         # React context providers
│   │   ├── I18nProvider.tsx
│   │   ├── ThemeProvider.tsx
│   │   └── index.tsx
│   ├── router/           # Routing configuration
│   │   ├── routes.tsx
│   │   └── index.tsx
│   ├── store/            # Global state management
│   │   ├── useSettingStore.ts
│   │   ├── usePermissionStore.ts
│   │   ├── useUserStore.ts
│   │   └── index.ts
│   ├── App.tsx           # Root component
│   └── main.tsx          # Application entry point
├── features/             # Feature modules
│   ├── auth/            # Authentication feature
│   │   ├── components/
│   │   ├── hooks/
│   │   ├── services/
│   │   ├── types/
│   │   └── routes/
│   ├── dashboard/       # Dashboard feature
│   └── master/          # Master data feature
└── shared/              # Shared resources
    ├── components/      # Reusable UI components
    │   ├── ui/         # Basic UI components
    │   ├── layout/     # Layout components
    │   └── error/      # Error handling components
    ├── hooks/          # Custom React hooks
    ├── lib/            # Third-party library configurations
    │   ├── axios/      # HTTP client setup
    │   ├── react-query/ # Server state management
    │   ├── i18n/       # Internationalization
    │   └── theme/      # UI theme configuration
    ├── types/          # TypeScript type definitions
    ├── utils/          # Utility functions
    └── constants/      # Application constants
```

## Technology Stack

### Core Technologies
- **React 18.3.1**: UI library with concurrent features
- **TypeScript 5.7.2**: Type safety and developer experience
- **Vite 6.0.3**: Build tool and development server

### State Management
- **Zustand 5.0.1**: Lightweight client state management
- **TanStack React Query 5.62.7**: Server state management and caching
- **Jotai 2.10.3**: Atomic state management for complex scenarios
- **Valtio 2.1.2**: Proxy-based state for mutable updates

### UI Framework
- **Material-UI 6.1.8**: Component library and design system
- **Styled Components 6.1.13**: CSS-in-JS styling
- **Framer Motion 11.12.0**: Animation library

### Routing
- **React Router DOM 6.30.1**: Client-side routing

### Development Tools
- **ESLint 9.17.0**: Code linting
- **Prettier 3.4.2**: Code formatting
- **Vitest 2.1.8**: Unit testing
- **Playwright 1.49.1**: End-to-end testing
- **Storybook 8.4.7**: Component development

## State Management Strategy

### Client State (Zustand)
Used for:
- UI state (theme, sidebar, modals)
- User preferences
- Application settings
- Permission state

```typescript
// Example store
interface SettingStore {
  theme: 'light' | 'dark'
  language: string
  sidebarOpen: boolean
  toggleTheme: () => void
  setLanguage: (lang: string) => void
  toggleSidebar: () => void
}

export const useSettingStore = create<SettingStore>((set) => ({
  theme: 'light',
  language: 'vi',
  sidebarOpen: true,
  toggleTheme: () => set((state) => ({ 
    theme: state.theme === 'light' ? 'dark' : 'light' 
  })),
  setLanguage: (language) => set({ language }),
  toggleSidebar: () => set((state) => ({ 
    sidebarOpen: !state.sidebarOpen 
  })),
}))
```

### Server State (React Query)
Used for:
- API data fetching
- Caching and synchronization
- Background updates
- Optimistic updates

```typescript
// Example query
export const useProducts = () => {
  return useQuery({
    queryKey: ['products'],
    queryFn: () => productService.getProducts(),
    staleTime: 5 * 60 * 1000, // 5 minutes
  })
}

// Example mutation
export const useCreateProduct = () => {
  const queryClient = useQueryClient()
  
  return useMutation({
    mutationFn: productService.createProduct,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] })
    },
  })
}
```

## Component Architecture

### Component Types

#### 1. Page Components
- Top-level route components
- Handle data fetching and error states
- Compose feature components

#### 2. Feature Components
- Business logic components
- Domain-specific functionality
- Use feature-specific hooks and services

#### 3. Shared Components
- Reusable UI components
- No business logic
- Configurable through props

#### 4. Layout Components
- Application structure
- Navigation and routing
- Global UI elements

### Component Patterns

#### Compound Components
```typescript
// Usage
<DataTable>
  <DataTable.Header>
    <DataTable.Title>Products</DataTable.Title>
    <DataTable.Actions>
      <Button>Add Product</Button>
    </DataTable.Actions>
  </DataTable.Header>
  <DataTable.Body data={products} />
  <DataTable.Footer>
    <Pagination />
  </DataTable.Footer>
</DataTable>
```

#### Render Props
```typescript
<DataFetcher
  query={useProducts}
  render={({ data, loading, error }) => (
    <ProductList products={data} loading={loading} error={error} />
  )}
/>
```

#### Custom Hooks
```typescript
// Business logic extraction
const useProductManagement = () => {
  const products = useProducts()
  const createProduct = useCreateProduct()
  const updateProduct = useUpdateProduct()
  const deleteProduct = useDeleteProduct()
  
  return {
    products,
    actions: {
      create: createProduct.mutate,
      update: updateProduct.mutate,
      delete: deleteProduct.mutate,
    },
    loading: products.isLoading,
    error: products.error,
  }
}
```

## Data Flow

### 1. User Interaction
```
User Action → Component → Hook → Service → API
```

### 2. Data Updates
```
API Response → React Query → Component Re-render
```

### 3. State Updates
```
User Action → Store Action → State Update → Component Re-render
```

## Error Handling

### Error Boundaries
```typescript
// Feature-level error boundary
<ErrorBoundary fallback={<FeatureErrorFallback />}>
  <FeatureComponent />
</ErrorBoundary>

// Global error boundary
<ErrorBoundary fallback={<GlobalErrorFallback />}>
  <App />
</ErrorBoundary>
```

### API Error Handling
```typescript
// Global error handling in React Query
const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: (failureCount, error) => {
        if (error.status === 404) return false
        return failureCount < 3
      },
      onError: (error) => {
        toast.error(error.message)
      },
    },
  },
})
```

## Performance Optimization

### Code Splitting
- Route-based splitting with React.lazy
- Component-level splitting for heavy components
- Dynamic imports for libraries

### Bundle Optimization
- Tree shaking for unused code
- Chunk splitting for better caching
- Compression (gzip/brotli)

### Runtime Optimization
- React.memo for expensive components
- useMemo/useCallback for expensive computations
- Virtualization for large lists

## Security Considerations

### Authentication
- JWT token management
- Automatic token refresh
- Secure storage

### Authorization
- Role-based access control
- Route protection
- Component-level permissions

### Data Protection
- Input validation with Zod
- XSS prevention
- CSRF protection

## Testing Strategy

### Unit Tests (Vitest)
- Component testing with React Testing Library
- Hook testing
- Utility function testing
- Store testing

### Integration Tests
- Feature workflow testing
- API integration testing
- Component interaction testing

### E2E Tests (Playwright)
- User journey testing
- Cross-browser testing
- Visual regression testing

## Build and Deployment

### Development Build
```bash
npm run dev
```
- Hot module replacement
- Source maps
- Development tools

### Production Build
```bash
npm run build
```
- Code minification
- Bundle optimization
- Asset optimization

### Build Analysis
```bash
npm run build:analyze
```
- Bundle size analysis
- Dependency visualization
- Performance metrics

## Monitoring and Analytics

### Performance Monitoring
- Web Vitals tracking
- Bundle size monitoring
- Runtime performance metrics

### Error Tracking
- Sentry integration
- Error reporting
- Performance monitoring

### User Analytics
- User behavior tracking
- Feature usage analytics
- Performance insights

## Future Considerations

### Scalability
- Micro-frontend architecture
- Module federation
- Independent deployments

### Performance
- Server-side rendering (SSR)
- Static site generation (SSG)
- Edge computing

### Development Experience
- Design system evolution
- Developer tooling improvements
- Automated testing enhancements
