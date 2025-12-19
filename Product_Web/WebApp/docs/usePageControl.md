# usePageControl Hook Documentation

Hook này được thiết kế để lấy cấu hình UI động từ server cho các trang, bao gồm cấu hình bảng và form.

## Cách sử dụng cơ bản

```typescript
import { usePageControl } from '@/shared/hooks/queries/useSystemControl'

const MyPage = () => {
  const {
    isLoading,
    error,
    viewColumns,
    formControls,
    searchFields,
    hasData,
    refetch
  } = usePageControl('MASTER_MOLD')

  if (isLoading) return <Loading />
  if (error) return <Error onRetry={refetch} />
  if (!hasData) return <NoData />

  return (
    <div>
      {/* Sử dụng viewColumns cho DataGrid */}
      <DataGrid columns={viewColumns} rows={data} />
      
      {/* Sử dụng formControls cho form dynamic */}
      {formControls.map(control => (
        <FormField key={control.name} {...control} />
      ))}
    </div>
  )
}
```

## Hooks chuyên biệt

### useTableControls - Chỉ cho bảng
```typescript
import { useTableControls } from '@/shared/hooks/queries/useSystemControl'

const TableOnlyPage = () => {
  const { columns, isLoading, error } = useTableControls('MASTER_MOLD', 'view')
  
  return <DataGrid columns={columns} rows={data} />
}
```

### useFormControls - Chỉ cho form
```typescript
import { useFormControls } from '@/shared/hooks/queries/useSystemControl'

const FormOnlyPage = () => {
  const { formControls, searchFields, isLoading } = useFormControls('MASTER_MOLD')
  
  return (
    <form>
      {formControls.map(control => (
        <FormField key={control.name} {...control} />
      ))}
    </form>
  )
}
```

## Return Values

### usePageControl

| Property | Type | Description |
|----------|------|-------------|
| `isLoading` | boolean | Trạng thái loading |
| `error` | Error \| null | Lỗi nếu có |
| `refetch` | Function | Hàm để tải lại data |
| `controlData` | ControlViewType \| undefined | Data thô từ server |
| `viewColumns` | GridColDef[] | Cấu hình cột cho DataGrid |
| `insertColumns` | GridColDef[] | Cấu hình cột cho form tạo mới |
| `updateColumns` | GridColDef[] | Cấu hình cột cho form cập nhật |
| `formControls` | FormControl[] | Cấu hình controls cho form |
| `searchFields` | FormControl[] | Cấu hình fields cho tìm kiếm |
| `hasData` | boolean | Có data hay không |
| `columnCount` | number | Số lượng cột |
| `controlCount` | number | Số lượng controls |
| `getColumnByField` | Function | Tìm cột theo field name |
| `getControlByField` | Function | Tìm control theo field name |

## Caching

Hook sử dụng React Query với cấu hình:
- `staleTime`: 5 phút
- `gcTime`: 10 phút  
- `retry`: 3 lần
- `retryDelay`: Exponential backoff

## Screen Codes

Các mã màn hình được định nghĩa trong `SCREEN_CODESS`:
- `MASTER_MOLD`: Màn hình quản lý khuôn
- `MASTER_ITEM`: Màn hình quản lý sản phẩm
- `MASTER_CUSTOMER`: Màn hình quản lý khách hàng
- Và nhiều màn hình khác...

## Error Handling

```typescript
const { error, refetch } = usePageControl('MASTER_MOLD')

if (error) {
  return (
    <Alert severity="error" action={
      <Button onClick={() => refetch()}>Thử lại</Button>
    }>
      Lỗi: {error.message}
    </Alert>
  )
}
```

## Best Practices

1. **Kiểm tra loading và error states**
2. **Sử dụng hooks chuyên biệt khi chỉ cần một phần data**
3. **Cache được quản lý tự động, không cần lo về performance**
4. **Sử dụng refetch khi cần tải lại data**
5. **Screen code phải chính xác để lấy đúng cấu hình**
