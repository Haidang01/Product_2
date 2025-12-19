# Hướng Dẫn State Management

State management là một trong những khía cạnh quan trọng nhất trong việc phát triển ứng dụng React. Hướng dẫn này sẽ giúp bạn hiểu rõ các loại state trong ứng dụng và khi nào nên sử dụng chúng.

## Phân Loại State

### 1. UI State (Local)
State chỉ liên quan đến UI/UX của component cụ thể.

### 2. Form State (Local/Semi-Global)
State liên quan đến form và validation.

### 3. Server State (Global Cache)
Dữ liệu từ API được cache và quản lý.

### 4. Global State (App-wide)
State được chia sẻ giữa nhiều components không liên quan.

### 5. URL State (Navigation)
State được lưu trong URL.

## Công Nghệ State Management Trong Ứng Dụng

| Loại             | Công nghệ       | Use cases                                |
|------------------|-----------------|------------------------------------------|
| Local State      | `useState`      | Toggle, form inputs đơn giản, loading    |
| Semi-local State | `useReducer`    | Form phức tạp, state có logic update     |
| Context State    | Context API     | Theme, Language, UI preferences          |
| Server State     | React Query     | API data, caching, mutations             |
| Global State     | Zustand/Jotai   | Auth, user preferences, app configuration|
| Persistent State | localStorage    | Settings, preferences giữa các sessions  |
| URL State        | React Router    | Filters, search params, page identifiers |

## Guidelines: Khi nào dùng gì?

### Sử dụng useState khi:
- State chỉ thuộc về một component
- Logic update đơn giản (toggle, input đơn)
- Không cần chia sẻ state với component khác

```tsx
function Counter() {
  const [count, setCount] = useState(0);
  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

### Sử dụng useReducer khi:
- Logic update state phức tạp
- State có nhiều sub-fields liên quan
- Update state phụ thuộc vào state trước đó

```tsx
function todoReducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [...state, { id: Date.now(), text: action.text, completed: false }];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.id ? { ...todo, completed: !todo.completed } : todo
      );
    // More cases...
    default:
      return state;
  }
}

function TodoList() {
  const [todos, dispatch] = useReducer(todoReducer, []);
  
  const addTodo = (text) => {
    dispatch({ type: 'ADD_TODO', text });
  };
  
  // ...
}
```

### Sử dụng Context API khi:
- State cần được chia sẻ giữa nhiều components
- Props drilling sẽ trở nên phức tạp
- State không thay đổi thường xuyên
- Số lượng consumers vừa phải

```tsx
// ThemeContext.tsx
const ThemeContext = createContext({ theme: 'light', toggleTheme: () => {} });

export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');
  
  const toggleTheme = () => {
    setTheme(theme === 'light' ? 'dark' : 'light');
  };
  
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}

// Sử dụng
function ThemedButton() {
  const { theme, toggleTheme } = useContext(ThemeContext);
  return (
    <button 
      onClick={toggleTheme}
      style={{ background: theme === 'dark' ? '#333' : '#fff', color: theme === 'dark' ? '#fff' : '#333' }}
    >
      Toggle Theme
    </button>
  );
}
```

### Sử dụng React Query khi:
- Cần quản lý dữ liệu từ API
- Cần caching và invalidation strategy
- Xử lý loading/error state tự động
- Pagination, polling, retry logic

```tsx
// userService.ts
export function useUsers(params) {
  return useApiQuery(['users', params], '/users', params);
}

// UsersList.tsx
function UsersList() {
  const [page, setPage] = useState(1);
  const { data, isLoading, error } = useUsers({ page, pageSize: 10 });
  
  if (isLoading) return <Spinner />;
  if (error) return <ErrorMessage error={error} />;
  
  return (
    <div>
      <UsersTable users={data.items} />
      <Pagination 
        page={page}
        totalPages={data.totalPages}
        onPageChange={setPage}
      />
    </div>
  );
}
```

### Sử dụng Zustand khi:
- Cần global state giữa nhiều components không liên quan
- Muốn API đơn giản hơn Redux
- State thay đổi thường xuyên
- Cần selector để tránh re-render không cần thiết

```tsx
// authStore.ts
import create from 'zustand';

export const useAuthStore = create((set) => ({
  user: null,
  token: localStorage.getItem('token'),
  isAuthenticated: Boolean(localStorage.getItem('token')),
  
  login: (userData, token) => set(() => {
    localStorage.setItem('token', token);
    return { user: userData, token, isAuthenticated: true };
  }),
  
  logout: () => set(() => {
    localStorage.removeItem('token');
    return { user: null, token: null, isAuthenticated: false };
  }),
  
  updateUser: (userData) => set((state) => ({ 
    user: { ...state.user, ...userData }
  })),
}));

// Sử dụng trong component
function UserProfile() {
  const user = useAuthStore(state => state.user);
  const logout = useAuthStore(state => state.logout);
  
  return (
    <div>
      <h2>Welcome {user?.fullName}</h2>
      <button onClick={logout}>Logout</button>
    </div>
  );
}
```

### Sử dụng URL State khi:
- State cần được bookmark hoặc share qua URL
- Navigation history nên phản ánh state thay đổi
- Filters, sorting, pagination

```tsx
import { useSearchParams } from 'react-router-dom';

function ProductList() {
  const [searchParams, setSearchParams] = useSearchParams();
  const category = searchParams.get('category') || 'all';
  const page = parseInt(searchParams.get('page') || '1');
  
  const setCategory = (newCategory) => {
    searchParams.set('category', newCategory);
    searchParams.set('page', '1'); // Reset về trang 1 khi đổi category
    setSearchParams(searchParams);
  };
  
  const setPage = (newPage) => {
    searchParams.set('page', newPage.toString());
    setSearchParams(searchParams);
  };
  
  // Fetch data sử dụng category và page...
  
  return (
    <div>
      <CategoryFilter 
        selected={category}
        onChange={setCategory}
      />
      <ProductGrid products={products} />
      <Pagination
        page={page}
        totalPages={totalPages}
        onPageChange={setPage}
      />
    </div>
  );
}
```

## Best Practices

1. **Phân loại state trước khi triển khai**:
   - UI/UX state → Local state
   - Shared data → Context hoặc Global state
   - Server data → React Query

2. **Tránh lạm dụng global state**:
   - Chỉ đưa vào global những gì thực sự cần thiết
   - Chia nhỏ global state thành các store/context riêng biệt
   - Sử dụng selectors để giảm re-renders

3. **Hiệu suất**:
   - Tránh re-render không cần thiết với `memo`, `useMemo`, và `useCallback`
   - Sử dụng selectors khi lấy state từ global stores
   - Memoize expensive calculations

4. **Server State**: 
   - Sử dụng React Query cho mọi API data
   - Cấu hình staleTime, cacheTime phù hợp
   - Invalidate cache khi cần thiết

5. **Debug**:
   - Sử dụng React DevTools để debug component tree
   - Sử dụng React Query DevTools để theo dõi cache
   - Đối với Zustand, sử dụng devtools middleware

## Ví dụ Về State Phân Tầng

```tsx
// Component với đủ loại state
function ProductCatalog() {
  // Local UI state
  const [isFilterOpen, setIsFilterOpen] = useState(false);
  
  // URL state
  const [searchParams, setSearchParams] = useSearchParams();
  const category = searchParams.get('category') || 'all';
  const page = parseInt(searchParams.get('page') || '1');
  
  // Server state với React Query
  const { data, isLoading } = useApiQuery(
    ['products', { category, page }],
    '/products',
    { category, page, pageSize: 10 }
  );
  
  // Global state
  const { isAuthenticated } = useAuthStore();
  const { theme } = useThemeStore();
  
  // Functions to update state
  const toggleFilters = () => setIsFilterOpen(!isFilterOpen);
  
  const updateCategory = (newCategory) => {
    searchParams.set('category', newCategory);
    searchParams.set('page', '1');
    setSearchParams(searchParams);
  };
  
  // Render UI...
}
```

## Kết luận

State management trong React là cân bằng giữa đơn giản và mạnh mẽ. Sử dụng đúng công cụ cho đúng loại state sẽ giúp ứng dụng dễ maintain và scale.

- **Local state**: `useState`, `useReducer` cho UI và form state
- **Server state**: React Query cho API data
- **Global state**: Zustand/Jotai cho app-wide state
- **URL state**: React Router hooks cho navigation state

Bằng cách tuân thủ những guidelines này, code của bạn sẽ dễ hiểu, dễ bảo trì, và có hiệu suất tốt hơn.
