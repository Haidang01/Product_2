# i18n Best Practices Guide

## Nguyên tắc sử dụng i18n keys

### ✅ SỬ DỤNG KEYS CHUNG
Ưu tiên sử dụng các keys chung có sẵn thay vì tạo keys riêng cho từng màn hình:

```typescript
// ❌ Tránh tạo keys riêng cho messages chung
t('saleOrder.uploadFileSuccess')
t('productPage.saveSuccess') 
t('customerPage.deleteError')

// ✅ Sử dụng keys chung
t('message.upload_file_success')
t('message.save_success') 
t('message.genericError')
```

### 🎯 CHỈ TẠO KEYS RIÊNG KHI CẦN THIẾT
Chỉ tạo keys riêng cho:
- **Page titles**: `saleOrder.title`, `productPage.title`
- **Business logic specific messages**: `saleOrder.poDateValidation`
- **File names**: `saleOrder.fileName`
- **Domain-specific terms**: Thuật ngữ chuyên môn không thể dùng chung

## Cấu trúc i18n Keys

### 📁 Common Keys (Dùng chung)
```json
{
  "loading": "Đang tải...",
  "error": "Có lỗi xảy ra",
  "noData": "Không có dữ liệu",
  
  "button": {
    "search": "Tìm kiếm",
    "add": "Thêm mới", 
    "edit": "Chỉnh sửa",
    "delete": "Xóa",
    "save": "Lưu",
    "cancel": "Hủy bỏ",
    "upload_file": "Tải lên file",
    "download_template": "Tải file mẫu"
  },
  
  "message": {
    "save_success": "Lưu thành công!",
    "delete_success": "Xóa thành công!",
    "upload_file_success": "Upload thành công!",
    "upload_file_error": "Lỗi khi upload file!",
    "genericError": "Có lỗi xảy ra!",
    "networkError": "Lỗi mạng!",
    "uploadError": "Lỗi khi upload dữ liệu!"
  },
  
  "alert": {
    "are_you_sure": "Bạn có chắc chắn?",
    "cannot_undo": "Hành động này không thể hoàn tác!",
    "confirm_delete": "Có, xóa nó!",
    "cancel_delete": "Không, giữ lại"
  },
  
  "dialog": {
    "title": {
      "add": "Thêm mới",
      "edit": "Chỉnh sửa",
      "upload_file": "Tải lên file"
    }
  }
}
```

### 🏠 Page-specific Keys (Chỉ khi cần thiết)
```json
{
  "saleOrder": {
    "title": "Quản lý đơn đặt hàng từ khách hàng",
    "poDateValidation": "Ngày đặt hàng không được lớn hơn ngày giao hàng",
    "fileName": "saleOrder.xlsx"
  },
  
  "productPage": {
    "title": "Quản lý sản phẩm",
    "batchExpiredWarning": "Lô hàng sắp hết hạn",
    "fileName": "products.xlsx"
  }
}
```

## Mapping Messages

### 📋 Message Type Mapping
| Loại Message | Key Chung | Ví dụ |
|-------------|-----------|-------|
| Upload success | `message.upload_file_success` | "Upload thành công!" |
| Upload error | `message.uploadError` | "Lỗi khi upload dữ liệu!" |
| Save success | `message.save_success` | "Lưu thành công!" |
| Delete success | `message.delete_success` | "Xóa thành công!" |
| Generic error | `message.genericError` | "Có lỗi xảy ra!" |
| Network error | `message.networkError` | "Lỗi mạng!" |
| Loading | `loading` | "Đang tải..." |

### 🔘 Button Label Mapping
| Button | Key Chung | Ví dụ |
|--------|-----------|-------|
| Tìm kiếm | `button.search` | "Tìm kiếm" |
| Thêm mới | `button.add` | "Thêm mới" |
| Chỉnh sửa | `button.edit` | "Chỉnh sửa" |
| Xóa | `button.delete` | "Xóa" |
| Lưu | `button.save` | "Lưu" |
| Upload | `button.upload_file` | "Tải lên file" |
| Download template | `button.download_template` | "Tải file mẫu" |

## Examples

### ✅ Good Examples
```typescript
// SaleOrderPage.tsx
const SaleOrderPage = () => {
  const { t } = useTranslation()
  
  // Page title - specific
  <PageHelmet title={t('saleOrder.title')} />
  
  // Common messages
  toast.success(t('message.upload_file_success'))
  toast.error(t('message.uploadError'))
  globalLoading.show(t('loading'))
  
  // Business validation - specific
  toast.error(t('saleOrder.poDateValidation'))
  
  // Common buttons
  children: t('button.add')
  children: t('button.edit')
  children: t('button.delete')
}
```

### ❌ Bad Examples
```typescript
// Tránh tạo keys trùng lặp
t('saleOrder.uploadSuccess')  // ❌ Thay bằng message.upload_file_success
t('saleOrder.loadingData')   // ❌ Thay bằng loading
t('saleOrder.saveSuccess')   // ❌ Thay bằng message.save_success
t('saleOrder.addButton')     // ❌ Thay bằng button.add
```

## Benefits

### 🎯 Ưu điểm của việc dùng keys chung:
1. **Consistency**: Thống nhất message trên toàn ứng dụng
2. **Maintainability**: Dễ maintain và update
3. **Translation efficiency**: Translator chỉ cần dịch một lần
4. **Reduced bundle size**: Giảm kích thước file i18n
5. **Developer experience**: Developer không cần nghĩ ra keys mới

### 🔄 Khi nào tạo keys riêng:
- Business logic validation messages
- Page/feature specific terminology  
- File names cho export/import
- Technical terms không có equivalent chung

## Migration Strategy

Khi refactor existing code:
1. **Audit**: Tìm tất cả hardcoded strings
2. **Categorize**: Phân loại common vs specific
3. **Map**: Map với existing common keys
4. **Create**: Chỉ tạo keys mới khi thực sự cần
5. **Test**: Test trên cả 3 ngôn ngữ (vi, en, ja)
