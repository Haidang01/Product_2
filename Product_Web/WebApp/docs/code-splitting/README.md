# Tối ưu Bundle Size và Code Splitting

Thư mục này chứa các cải tiến code splitting và tối ưu bundle size cho ứng dụng HD Product Web React.

## Tài liệu hướng dẫn

Vui lòng đọc hướng dẫn chi tiết trong file `BUNDLE_OPTIMIZATION.md` trong thư mục `/docs` để hiểu đầy đủ các cải tiến và cách sử dụng chúng.

## Các thay đổi chính

1. **Cải tiến Vite config**:
   - Tối ưu cấu hình `manualChunks` với phân tách thông minh
   - Thêm `splitVendorChunkPlugin` và plugin phân tích bundle
   - Cấu hình PWA và caching nâng cao

2. **Lazy Import Utilities**:
   - `lazyImport` và `lazyModule` để import components với type-safety
   - Hỗ trợ webpackChunkName cho việc nhận dạng chunks

3. **Loadable Component nâng cao**:
   - Hỗ trợ preload
   - Custom fallback
   - Type-safety đầy đủ

4. **PreloadLink Component**:
   - Link thông minh với khả năng preload khi hover
   - Tự động tải trước tài nguyên

5. **Lazy Loading Hooks**:
   - `useModuleLoader` để tải modules theo yêu cầu
   - `usePreloadModules` cho việc preload khi browser idle
   - `useDynamicImport` để sử dụng dynamic import dễ dàng

## Cách sử dụng

### Lazy Loading

```tsx
import { lazyModule } from '@/shared/utils/lazy-import';
import { Loadable } from '@/shared/components/ui';

// Lazy load module
const MyPage = lazyModule(() => 
  import(/* webpackChunkName: "my-feature" */ './MyPage')
);

// Sử dụng với Loadable
const OptimizedPage = Loadable(MyPage);
```

### Preload Link

```tsx
import { PreloadLink } from '@/shared/components/ui';

// Sử dụng với component preloadable
<PreloadLink to="/dashboard" component={OptimizedDashboardPage}>
  Dashboard
</PreloadLink>
```

### Dynamic Import Hook

```tsx
import { useDynamicImport } from '@/shared/hooks/useLazyModule';

// Trong component
useDynamicImport(() => import('./MyComponent'));
```
