# Hướng dẫn tối ưu Bundle Size và Code Splitting trong React

## Tổng quan

Tài liệu này mô tả chiến lược tối ưu kích thước bundle và code splitting được áp dụng trong ứng dụng HD Product Web React. Những tối ưu này giúp cải thiện thời gian tải trang, tăng performance và tạo trải nghiệm người dùng tốt hơn.

## Các kỹ thuật đã triển khai

### 1. Code Splitting theo Route

Code splitting theo route là kỹ thuật phân tách code theo từng tuyến đường, giúp ứng dụng chỉ tải những phần cần thiết khi người dùng điều hướng đến một trang cụ thể.

```tsx
// Cấu trúc lazy load hiệu quả
const DashboardPage = lazyModule(() => 
  import(/* webpackChunkName: "dashboard-page" */ '../pages/DashboardPage')
);
```

### 2. Chunk Splitting thông minh

Ứng dụng tách các phần phụ thuộc bên ngoài (node_modules) thành các chunk riêng biệt để tối ưu caching và giảm kích thước tải xuống ban đầu:

```js
// Trong vite.config.ts
manualChunks: (id) => {
  if (id.includes('node_modules')) {
    if (id.includes('react') || id.includes('scheduler') || id.includes('react-dom')) {
      return 'vendor-react';
    }
    if (id.includes('@mui')) {
      return 'vendor-mui';
    }
    // Các chunk khác...
  }
  
  // Tách code theo features
  if (id.includes('/features/auth/')) {
    return 'feature-auth';
  }
  // Các feature khác...
}
```

### 3. Preloading và Prefetching

Ứng dụng sử dụng preloading và prefetching để tải trước các tài nguyên quan trọng:

```tsx
// Preload components quan trọng
if (typeof window !== 'undefined') {
  const preloadLogin = () => {
    if ('preload' in OptimizedLoginPage) {
      OptimizedLoginPage.preload?.()
    }
  }
  
  // Preload sau khi trang tải xong
  setTimeout(preloadLogin, 2000)
}
```

### 4. Lazy Loading Component với Type Safety

Chúng tôi đã tạo các tiện ích để đảm bảo lazy loading an toàn về kiểu:

```ts
// Trong lazy-import.ts
export function lazyImport<
  T extends ComponentType<any>,
  I extends { [K2 in K]: T },
  K extends keyof I
>(factory: () => Promise<I>, name: K): I {
  return Object.create({
    [name]: lazy(() => factory().then((module) => ({ default: module[name] })))
  });
}
```

### 5. Compression và Caching

Các file được nén với gzip và brotli để giảm kích thước truyền tải. Cấu hình Service Worker giúp tận dụng caching hiệu quả cho các tài nguyên tĩnh.

## Hướng dẫn sử dụng

### Cách thêm một trang mới với code splitting

1. Import page của bạn sử dụng lazyModule:

```tsx
import { lazyModule } from '@/shared/utils/lazy-import';

// Định nghĩa webpackChunkName để nhận dạng chunk
const MyNewPage = lazyModule(() => 
  import(/* webpackChunkName: "feature-my-new" */ '../pages/MyNewPage')
);
```

2. Wrap component với Loadable:

```tsx
import { Loadable } from '@/shared/components/ui';

const OptimizedMyNewPage = Loadable(MyNewPage, {
  preload: true // Tùy chọn: có thể preload nếu là trang quan trọng
});
```

3. Sử dụng trong routes:

```tsx
<Route path="/my-new-page" element={<OptimizedMyNewPage />} />
```

### Tối ưu imports

- Sử dụng AutoImport đã được cấu hình cho các thư viện phổ biến
- Hạn chế import toàn bộ thư viện, chỉ import những gì cần thiết
- Sử dụng alias paths để tránh imports lồng nhau dài dòng

```tsx
// Thay vì:
import { Button } from '../../../../shared/components/ui/Button';

// Sử dụng:
import { Button } from '@/shared/components/ui';
```

### Kiểm tra kích thước bundle

Chúng tôi đã thêm plugin visualizer để tạo báo cáo về kích thước bundle:

1. Chạy build: `npm run build`
2. Mở file phân tích: `dist/stats.html`
3. Xác định các thành phần lớn và tìm cách tối ưu hơn

## Sử dụng các Component Utility

### Loadable

Component `Loadable` bọc lazy components để xử lý Suspense và loading states:

```tsx
const MyLazyComponent = lazyModule(() => import('./MyComponent'));
const OptimizedComponent = Loadable(MyLazyComponent, {
  fallback: <CustomLoader />, // Tùy chọn
  preload: true // Tùy chọn
});
```

### LazyImport

Utility `lazyImport` giúp import các export có tên từ một module:

```tsx
const { ComponentOne, ComponentTwo } = lazyImport(
  () => import('./MyComponents'),
  ['ComponentOne', 'ComponentTwo']
);
```

## Các lưu ý quan trọng

1. **Kích thước các chunks**: Cân bằng giữa số lượng chunks và kích thước mỗi chunk. Quá nhiều chunks nhỏ có thể gây ra chi phí HTTP request cao, trong khi chunks quá lớn làm chậm thời gian tải ban đầu.

2. **Route-based splitting**: Ưu tiên phân chia code theo routes vì đây là cách tự nhiên và hiệu quả nhất.

3. **Bundle analysis**: Thường xuyên phân tích kích thước bundle để xác định các cơ hội tối ưu hóa.

4. **Third-party libraries**: Cẩn thận với các thư viện lớn. Cân nhắc alternatives nhẹ hơn hoặc sử dụng kỹ thuật tree-shaking.

5. **Dynamic imports**: Sử dụng dynamic imports cho các tính năng ít được sử dụng hoặc lớn.
