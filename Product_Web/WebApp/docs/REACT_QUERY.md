# Hướng dẫn sử dụng React Query

## Giới thiệu

Tài liệu này mô tả cách sử dụng React Query trong dự án HD Product Web React. React Query là một thư viện quản lý state bất đồng bộ, giúp quản lý việc tải, caching, đồng bộ và cập nhật dữ liệu server một cách hiệu quả.

## Cấu hình cơ bản

Dự án đã được cấu hình với React Query Provider và các tùy chọn mặc định tối ưu:

```tsx
// Trong src/app/providers/QueryProvider.tsx
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 5 * 60 * 1000, // 5 phút
      gcTime: 10 * 60 * 1000,   // 10 phút
      retry: 1,
      refetchOnWindowFocus: import.meta.env.PROD, // Chỉ refetch trong production
      refetchOnMount: true,
    },
    mutations: {
      retry: 0,
      useErrorBoundary: true,
    },
  },
});

export function QueryProvider({ children }: { children: React.ReactNode }) {
  return (
    <QueryClientProvider client={queryClient}>
      {children}
      {import.meta.env.DEV && <ReactQueryDevtools />}
    </QueryClientProvider>
  );
}
```

## Custom Hooks

Dự án đã tạo các hooks tiện ích để sử dụng React Query dễ dàng hơn:

### 1. useQuery Cơ bản

```tsx
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';

export function useProductQuery(productId: string) {
  return useQuery({
    queryKey: ['product', productId],
    queryFn: () => apiClient.get(`/products/${productId}`),
    enabled: !!productId, // Chỉ query khi có productId
  });
}
```

### 2. useMutation

```tsx
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';

export function useCreateProduct() {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: (newProduct) => apiClient.post('/products', newProduct),
    onSuccess: () => {
      // Invalidate và refetch data sau khi tạo thành công
      queryClient.invalidateQueries({ queryKey: ['products'] });
      toast.success('Sản phẩm đã được tạo thành công');
    },
  });
}
```

### 3. useInfiniteQuery cho Pagination

```tsx
import { useInfiniteQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';

export function useProductsInfiniteQuery(filter = {}) {
  return useInfiniteQuery({
    queryKey: ['products', 'infinite', filter],
    queryFn: ({ pageParam = 1 }) => 
      apiClient.get('/products', { params: { page: pageParam, ...filter } }),
    getNextPageParam: (lastPage) => {
      // Logic xác định trang tiếp theo
      if (lastPage.hasMore) {
        return lastPage.currentPage + 1;
      }
      return undefined;
    },
  });
}
```

## Query Keys

Để đảm bảo tính nhất quán và dễ quản lý, chúng tôi tuân theo quy ước sau về query keys:

### Quy ước đặt tên

```typescript
// List / Index resources - mảng ít nhất 2 phần tử
['products'] // Danh sách tất cả sản phẩm
['products', { status: 'active' }] // Danh sách có filter

// Detail resources - mảng ít nhất 2 phần tử với ID
['product', productId] // Chi tiết một sản phẩm

// Nested resources
['products', productId, 'variants'] // Danh sách variants của một sản phẩm
```

### Query Key Factory

Để đảm bảo tính nhất quán, chúng ta sử dụng query key factories:

```typescript
// src/shared/hooks/queries/keys.ts
export const queryKeys = {
  products: {
    all: ['products'] as const,
    lists: () => [...queryKeys.products.all, 'list'] as const,
    list: (filters: string) => [...queryKeys.products.lists(), { filters }] as const,
    details: () => [...queryKeys.products.all, 'detail'] as const,
    detail: (id: string) => [...queryKeys.products.details(), id] as const,
  },
  // Các entities khác
};
```

## Xử lý lỗi

Dự án đã cấu hình xử lý lỗi tập trung:

```tsx
import { useErrorTracking } from '@/shared/hooks/useErrorTracking';

export function useProductQuery(productId: string) {
  const { trackError } = useErrorTracking();
  
  return useQuery({
    queryKey: ['product', productId],
    queryFn: () => apiClient.get(`/products/${productId}`),
    onError: (error) => {
      trackError(error, {
        context: 'Product Query',
        data: { productId }
      });
    }
  });
}
```

## Optimistic Updates

Để tạo trải nghiệm người dùng mượt mà, chúng ta sử dụng optimistic updates:

```tsx
export function useUpdateProduct() {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: ({ id, data }) => apiClient.put(`/products/${id}`, data),
    // Cập nhật ngay lập tức trong cache trước khi gửi request
    onMutate: async ({ id, data }) => {
      // Cancel any outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['product', id] });
      
      // Lưu giá trị trước đó
      const previousProduct = queryClient.getQueryData(['product', id]);
      
      // Optimistically update giá trị mới
      queryClient.setQueryData(['product', id], old => ({
        ...old,
        ...data,
      }));
      
      // Return giá trị trước đó để có thể rollback nếu cần
      return { previousProduct };
    },
    
    // Nếu mutation thất bại, sử dụng context để rollback
    onError: (err, { id }, context) => {
      queryClient.setQueryData(['product', id], context?.previousProduct);
    },
    
    // Luôn refetch sau khi mutation hoàn thành
    onSettled: (data, error, { id }) => {
      queryClient.invalidateQueries({ queryKey: ['product', id] });
    },
  });
}
```

## Prefetching

Prefetching data có thể cải thiện trải nghiệm người dùng đáng kể:

```tsx
export function ProductList() {
  const queryClient = useQueryClient();
  const { data: products } = useProductsQuery();
  
  // Prefetch detail khi hover vào sản phẩm
  const prefetchProductDetails = (productId) => {
    queryClient.prefetchQuery({
      queryKey: ['product', productId],
      queryFn: () => apiClient.get(`/products/${productId}`),
      staleTime: 10 * 60 * 1000, // 10 minutes
    });
  };
  
  return (
    <div>
      {products?.map(product => (
        <div 
          key={product.id}
          onMouseEnter={() => prefetchProductDetails(product.id)}
        >
          {product.name}
        </div>
      ))}
    </div>
  );
}
```

## Suspense Mode

React Query hỗ trợ Suspense cho data fetching:

```tsx
import { Suspense } from 'react';
import { useQuery } from '@tanstack/react-query';

function ProductDetail({ productId }) {
  // Suspense-enabled query không trả về trạng thái loading
  const { data } = useQuery({
    queryKey: ['product', productId],
    queryFn: () => apiClient.get(`/products/${productId}`),
    suspense: true,
  });
  
  return <div>{data.name}</div>;
}

// Trong component cha
function App() {
  return (
    <Suspense fallback={<div>Loading...</div>}>
      <ProductDetail productId="123" />
    </Suspense>
  );
}
```

## Best Practices

1. **Luôn sử dụng queryKey chính xác**: Đảm bảo rằng queryKey mô tả đúng dữ liệu bạn đang tìm nạp.

2. **Sử dụng useErrorBoundary đúng cách**: Với những lỗi nghiêm trọng ảnh hưởng đến UX, hãy đặt `useErrorBoundary: true`.

3. **Sử dụng staleTime phù hợp**: Cân nhắc thời gian dữ liệu cần được coi là "tươi" trước khi refetch.

4. **Sử dụng keepPreviousData**: Đặc biệt hữu ích cho pagination để tránh UI nhấp nháy.

```tsx
const { data, isPreviousData } = useQuery({
  queryKey: ['products', page],
  queryFn: () => apiClient.get(`/products?page=${page}`),
  keepPreviousData: true, // Giữ lại dữ liệu cũ trong khi tải dữ liệu mới
});
```

5. **Sử dụng enabled để điều kiện hóa queries**: Chỉ gọi API khi có đủ thông tin cần thiết.

6. **Sử dụng select để chuyển đổi dữ liệu**: Tránh biến đổi dữ liệu trong renders.

```tsx
const { data: productNames } = useQuery({
  queryKey: ['products'],
  queryFn: () => apiClient.get('/products'),
  select: (data) => data.map(product => product.name), // Chỉ lấy tên sản phẩm
});
```

7. **Kết hợp với TypeScript**: Luôn định nghĩa kiểu cho data, error và variables để có type safety đầy đủ.

```typescript
interface Product {
  id: string;
  name: string;
  price: number;
}

function useProductQuery(productId: string) {
  return useQuery<Product, Error>({
    queryKey: ['product', productId],
    queryFn: () => apiClient.get(`/products/${productId}`),
  });
}
```

## Debugging

1. **Sử dụng React Query Devtools**: Cung cấp UI để kiểm tra queries, mutations, và cache.

2. **Cache tồn tại bao lâu?**: Mặc định, cấu hình dự án là:
   - staleTime: 5 phút (dữ liệu không được coi là "cũ" trong 5 phút)
   - gcTime: 10 phút (dữ liệu inactive được giữ trong cache 10 phút)

3. **Kiểm tra cache**: Sử dụng `queryClient.getQueryData()` để kiểm tra data trong cache.

## Kết luận

React Query giúp quản lý state server-side một cách hiệu quả. Bằng cách tuân theo các conventions và best practices được mô tả trong tài liệu này, chúng ta có thể xây dựng ứng dụng với trải nghiệm người dùng mượt mà và hiệu suất cao.
