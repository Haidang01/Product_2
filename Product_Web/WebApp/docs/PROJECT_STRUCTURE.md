# 🏗️ Cấu Trúc Dự Án Tối Ưu

## 📁 **Cấu Trúc Thư Mục Được Đề Xuất:**

```
src/
├── shared/                     # Code dùng chung
│   ├── hooks/
│   │   ├── queries/           # React Query hooks chung
│   │   │   └── useBaseQueries.ts
│   │   ├── forms/             # Form utilities hooks
│   │   │   └── useFormUtils.ts
│   │   ├── utils/             # Utility hooks
│   │   │   ├── useDataTable.ts
│   │   │   └── useModals.ts
│   │   └── usePermission.ts   # Permission hook
│   ├── api/
│   │   └── services/          # API services
│   │       └── moldService.ts
│   ├── types/                 # TypeScript interfaces
│   │   └── mold.ts
│   ├── constants/             # Constants & configurations
│   │   └── index.ts
│   └── utils/                 # Utility functions
│       ├── dateUtils.ts
│       └── fileUtils.ts
│
├── features/                   # Business logic theo domain
│   └── master/
│       └── mold/
│           ├── components/    # Components riêng cho mold
│           │   ├── MoldDataTable.tsx
│           │   └── MoldFormDialog.tsx
│           ├── hooks/         # Hooks riêng cho mold business logic
│           │   └── useMold.ts
│           └── pages/         # Pages của mold feature
│               └── MoldPage.tsx
│
└── pages/                     # Route pages (wrappers)
    └── master/
        └── index.tsx          # Route definitions
```

## 🎯 **Nguyên Tắc Phân Chia:**

### **Shared Hooks:**
- **`/shared/hooks/queries/`**: Base React Query hooks có thể tái sử dụng
- **`/shared/hooks/forms/`**: Form utilities (validation, state management)
- **`/shared/hooks/utils/`**: Utility hooks (modal management, table state)
- **`/shared/hooks/`**: System-wide hooks (permissions, auth)

### **Feature Hooks:**
- **`/features/*/hooks/`**: Business logic hooks specific cho từng domain
- Sử dụng shared hooks làm base và customize cho nghiệp vụ cụ thể

### **Benefits:**
✅ **Tái sử dụng**: Shared hooks dùng cho nhiều features
✅ **Maintainability**: Logic tách biệt theo domain
✅ **Testing**: Dễ test từng layer riêng biệt
✅ **Scalability**: Dễ mở rộng khi thêm features mới
✅ **Type Safety**: TypeScript types được centralize

### **Example Usage:**
```typescript
// Feature hook sử dụng shared base hooks
export const useMold = () => {
  const queryKeys = MOLD_QUERY_KEYS;
  
  // Sử dụng base hooks từ shared
  const listQuery = useListQuery(queryKeys.lists(), moldService.searchMolds, ...);
  const createMutation = useCreateMutation(moldService.createMold, ...);
  
  // Business logic riêng cho mold
  const validateMoldCode = useCallback(...);
  
  return { ...listQuery, ...createMutation, validateMoldCode };
};
```

Cấu trúc này giúp:
- Code dễ maintain và scale
- Tránh duplicate logic
- Theo convention React best practices
- Phân tách rõ ràng giữa shared và feature-specific code
