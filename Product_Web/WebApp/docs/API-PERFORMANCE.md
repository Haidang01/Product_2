# Cải Thiện API Layer và Performance Monitoring

## Performance Monitoring với Sentry

Đã cấu hình thành công performance monitoring bằng Sentry và Web Vitals để theo dõi hiệu suất và lỗi trong ứng dụng.

### Các tính năng mới:

1. **Cấu hình Sentry**
   - Tracking lỗi runtime
   - Session replay để theo dõi trải nghiệm người dùng
   - Tích hợp với ErrorBoundary
   - Tùy chọn bật/tắt thông qua biến môi trường

2. **Web Vitals**
   - Đo lường các chỉ số hiệu suất quan trọng (CLS, FID, LCP, FCP, TTFB)
   - Báo cáo số liệu qua Sentry
   - Log kết quả trong development

3. **Error Handling**
   - Component ErrorFallback nâng cao với báo cáo lỗi
   - Hooks cho error tracking (`useErrorTracking`)
   - Tích hợp đầy đủ với React Error Boundary

## API Layer

Cải thiện lớp API để xử lý lỗi và tracking performance tốt hơn.

### Các tính năng mới:

1. **API Client nâng cao**
   - Performance tracking cho mọi API request
   - Token refresh tự động khi hết hạn
   - Xử lý lỗi toàn diện với toast notifications
   - Upload file với progress tracking
   - Tích hợp với Sentry để báo cáo lỗi API

2. **React Query**
   - Cấu hình tối ưu với stale time và retry logic
   - Query key management
   - Hooks tùy chỉnh cho GET, POST, PUT, DELETE
   - Pagination support
   - Invalidation helpers

3. **Service Pattern**
   - Mẫu triển khai API service với React Query
   - Type-safe interfaces
   - Cache management

## Hướng dẫn sử dụng

### Sử dụng API Client

Sử dụng apiMethods từ apiClient để gọi API:

```typescript
import { apiMethods } from '@/shared/lib/axios/apiClient';

// GET request
const data = await apiMethods.get<User[]>('/users', { role: 'admin' });

// POST request
const newUser = await apiMethods.post<User>('/users', { name: 'John', email: 'john@example.com' });

// PUT request
const updatedUser = await apiMethods.put<User>('/users/123', { name: 'John Doe' });

// DELETE request
await apiMethods.delete('/users/123');

// Upload file
const uploadResult = await apiMethods.upload(
  '/upload',
  file,
  (progress) => console.log(`Upload progress: ${progress}%`),
  { description: 'User avatar' }
);
```

### Sử dụng React Query Hooks

```typescript
import { useApiQuery, useApiMutation } from '@/shared/hooks/useReactQuery';

// Component sử dụng React Query
function UsersList() {
  // Fetch danh sách users
  const { data, isLoading, error } = useApiQuery(
    ['users'],
    '/users',
    { role: 'admin' }
  );
  
  // Mutation để tạo user mới
  const { mutate: createUser, isLoading: isCreating } = useApiMutation(
    '/users',
    'post',
    {
      onSuccess: (data) => {
        toast.success('Đã tạo user thành công');
        // Xử lý thành công
      }
    }
  );
  
  // Xử lý submit form
  const handleSubmit = (userData) => {
    createUser(userData);
  };
  
  // Render UI
  if (isLoading) return <Loading />;
  if (error) return <ErrorMessage error={error} />;
  
  return (
    <div>
      <UserForm onSubmit={handleSubmit} isSubmitting={isCreating} />
      <UserTable users={data} />
    </div>
  );
}
```

### Sử dụng Service Pattern

```typescript
import { UserService } from '@/shared/api/services/userService';

function UsersManager() {
  // Fetch users với pagination
  const { data, isLoading } = UserService.useGetUsers({
    page: 1,
    pageSize: 10,
    sortBy: 'createdAt',
    sortOrder: 'desc'
  });
  
  // Get user detail
  const { data: user } = UserService.useGetUser('123');
  
  // Create user mutation
  const { mutate: createUser } = UserService.useCreateUser();
  
  // Update user
  const { mutate: updateUser } = UserService.useUpdateUser('123');
  
  // Delete user
  const { mutate: deleteUser } = UserService.useDeleteUser();
  
  // Xử lý form
  const handleCreateUser = (userData) => {
    createUser(userData);
  };
  
  const handleUpdateUser = (userData) => {
    updateUser(userData);
  };
  
  const handleDeleteUser = (id) => {
    deleteUser(id);
  };
  
  // Render UI...
}
```

## Lưu ý

- Cấu hình Sentry yêu cầu có `VITE_SENTRY_DSN` trong file .env để hoạt động
- API Performance tracking tự động ghi nhận các API calls chậm (>1000ms)
- Token refresh tự động xảy ra khi token hết hạn, không cần xử lý thủ công
- React Query được cấu hình mặc định để tối ưu network và cache
