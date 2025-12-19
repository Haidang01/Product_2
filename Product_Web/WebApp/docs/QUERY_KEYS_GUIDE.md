# Query Keys Constants Usage Guide

## Mục đích
File `queryKeys.ts` cung cấp constants tập trung cho tất cả React Query keys để:
- Tránh typo khi gõ hardcoded strings
- Đồng bộ hóa keys giữa các components
- Dễ dàng refactor và maintain
- Type safety với TypeScript

## Sử dụng

### Import
```typescript
import { QUERY_KEYS, createQueryKey } from '@/shared/constants/queryKeys'
```

### Base Service Query Keys

#### 1. Search Query
```typescript
// ❌ Trước đây (hardcoded)
queryKey: ['base-service-search', screenCode, pageIndex, pageSize, criteria]

// ✅ Hiện tại (sử dụng constants)
queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode, pageIndex, pageSize, criteria]
```

#### 2. Detail Query
```typescript
// ❌ Trước đây
queryKey: ['base-service-detail', screenCode, id]

// ✅ Hiện tại
queryKey: [QUERY_KEYS.BASE_SERVICE.DETAIL, screenCode, id]
```

#### 3. Control Config Query
```typescript
// ❌ Trước đây
queryKey: ['base-service-control', screenCode]

// ✅ Hiện tại  
queryKey: [QUERY_KEYS.BASE_SERVICE.CONTROL, screenCode]
```

#### 4. Mutation Keys
```typescript
// Upsert
mutationKey: [QUERY_KEYS.BASE_SERVICE.UPSERT, screenCode]

// Delete
mutationKey: [QUERY_KEYS.BASE_SERVICE.DELETE, screenCode]

// Download Template
mutationKey: [QUERY_KEYS.BASE_SERVICE.DOWNLOAD_TEMPLATE, screenCode]

// Upload File
mutationKey: [QUERY_KEYS.BASE_SERVICE.UPLOAD_FILE, screenCode]
```

### Cache Invalidation
```typescript
// Invalidate search queries
queryClient.invalidateQueries({
  queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode],
})

// Invalidate tất cả base service queries cho một screen
queryClient.invalidateQueries({
  queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode],
})
```

### Helper Functions (Future Enhancement)
```typescript
// Sử dụng helper functions để tạo query keys
const searchKey = createQueryKey.baseServiceSearch(screenCode)
const detailKey = createQueryKey.baseServiceDetail(screenCode, id)
```

## Lợi ích

### 1. Type Safety
```typescript
// Constants được định nghĩa với `as const` để có type literal
const QUERY_KEYS = {
  BASE_SERVICE: {
    SEARCH: 'base-service-search',
    // ...
  }
} as const
```

### 2. Centralized Management
- Tất cả query keys ở một nơi
- Dễ dàng tìm kiếm và thay đổi
- Đồng bộ trên toàn bộ ứng dụng

### 3. Refactoring Safety
- IDE có thể tìm tất cả usages
- Auto-complete hỗ trợ
- Compile-time error nếu sai tên

### 4. Extensibility
Dễ dàng thêm query keys mới:
```typescript
export const QUERY_KEYS = {
  BASE_SERVICE: {
    // existing keys...
    NEW_OPERATION: 'base-service-new-operation',
  },
  
  // Specific service keys
  SALE_ORDER: {
    SEARCH: 'sale-order-search',
    ANALYTICS: 'sale-order-analytics',
  }
} as const
```

## Best Practices

### 1. Consistent Naming
- Sử dụng kebab-case cho string values: `'base-service-search'`
- Sử dụng SCREAMING_SNAKE_CASE cho constant names: `BASE_SERVICE.SEARCH`

### 2. Hierarchical Structure
```typescript
QUERY_KEYS = {
  [SERVICE_TYPE]: {
    [OPERATION]: 'service-type-operation'
  }
}
```

### 3. Query Key Arrays
Luôn sử dụng arrays cho query keys để consistency:
```typescript
// ✅ Good
queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode]

// ❌ Avoid
queryKey: QUERY_KEYS.BASE_SERVICE.SEARCH
```

## Examples

### useBaseServiceQuery.ts
```typescript
import { QUERY_KEYS } from '@/shared/constants/queryKeys'

export const useBaseServiceSearch = ({ service, criteria, pageIndex, pageSize }) => {
  return useQuery({
    queryKey: [
      QUERY_KEYS.BASE_SERVICE.SEARCH,
      service.getScreenCode(),
      pageIndex,
      pageSize,
      criteria,
    ],
    queryFn: () => service.search(criteria, pageIndex, pageSize),
  })
}
```

### SaleOrderPage.tsx
```typescript
import { QUERY_KEYS } from '@/shared/constants/queryKeys'

const uploadEditMutation = useMutation({
  mutationFn: (base64: string) => saleOrderService.uploadFileEdit(base64),
  onSuccess: () => {
    queryClient.invalidateQueries({
      queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, saleOrderService.getScreenCode()],
    })
  },
})
```
