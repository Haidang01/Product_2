# HD Product Web Application - Optimized Structure (src3)

## 🚀 Overview

This is the optimized version of the HD Product web application built with React 18, TypeScript, and modern development practices. The `src3` folder represents a complete restructure focused on scalability, maintainability, and developer experience.

## 📁 Project Structure

```
src3/
├── app/                    # Application configuration
│   ├── App.tsx            # Main app component
│   ├── main.tsx           # Entry point
│   ├── providers/         # Global providers
│   │   ├── index.tsx      # Combined providers
│   │   ├── ThemeProvider.tsx
│   │   └── I18nProvider.tsx
│   ├── router/            # Routing configuration
│   │   ├── index.tsx      # Router setup
│   │   └── routes.tsx     # Route definitions
│   └── store/             # Global state management
│       ├── index.ts       # Store exports
│       ├── useSettingStore.ts
│       ├── usePermissionStore.ts
│       └── useUserStore.ts
├── shared/                 # Shared utilities and components
│   ├── components/        # Reusable UI components
│   │   ├── ui/           # Basic UI components
│   │   ├── layout/       # Layout components
│   │   └── error/        # Error handling components
│   ├── hooks/            # Custom React hooks
│   ├── lib/              # Third-party library configurations
│   │   ├── axios/        # HTTP client setup
│   │   ├── react-query/  # Data fetching configuration
│   │   ├── i18n/         # Internationalization
│   │   └── theme/        # MUI theme configuration
│   ├── utils/            # Utility functions
│   │   ├── crypto.ts     # Encryption utilities
│   │   ├── format.ts     # Formatting helpers
│   │   ├── storage.ts    # Storage helpers
│   │   ├── validation.ts # Form validation
│   │   ├── performance.ts # Performance utilities
│   │   └── testing.ts    # Testing utilities
│   ├── types/            # TypeScript type definitions
│   │   ├── index.ts      # Type exports
│   │   ├── api.ts        # API types
│   │   ├── entities.ts   # Entity types
│   │   └── ui.ts         # UI component types
│   └── constants/        # Application constants
├── features/              # Feature-based modules
│   ├── auth/             # Authentication
│   ├── dashboard/        # Dashboard
│   ├── master/           # Master data management
│   ├── inventory/        # Inventory management
│   ├── sales/            # Sales management
│   └── system/           # System administration
├── assets/               # Static assets
├── styles/               # Global styles
└── __tests__/            # Test files
│   ├── utils/           # Utility functions
│   ├── constants/       # App constants
│   ├── types/           # TypeScript types
│   └── lib/             # Third-party library configurations
├── features/            # Feature-based modules
│   ├── auth/           # Authentication feature
│   ├── dashboard/      # Dashboard feature
│   ├── master/         # Master data management
│   ├── inventory/      # Inventory management
│   ├── sales/          # Sales management
│   └── system/         # System administration
├── assets/             # Static assets
│   ├── images/
│   ├── icons/
│   └── fonts/
└── styles/             # Global styles
    ├── globals.css
    ├── variables.scss
    └── themes/
```

## 🎯 Nguyên tắc thiết kế

### 1. **Feature-First Architecture**
- Mỗi feature là một module độc lập
- Có thể dễ dàng thêm/xóa features
- Tái sử dụng components giữa các features

### 2. **Separation of Concerns**
- `shared/`: Code dùng chung cho toàn app
- `features/`: Business logic riêng biệt
- `app/`: Configuration và setup

### 3. **Scalability**
- Dễ dàng mở rộng khi thêm features mới
- Components có thể được package thành library
- Clear boundaries giữa các modules

## 🔧 Tech Stack Integration

- **React Query**: Data fetching trong từng feature
- **Zustand**: State management cho từng feature
- **Material-UI**: Design system components
- **React Hook Form**: Form handling
- **i18next**: Internationalization
- **Framer Motion**: Animations
