# Hướng Dẫn Accessibility (A11y)

Tài liệu này cung cấp hướng dẫn về việc sử dụng các components và hooks accessibility đã được triển khai trong ứng dụng.

## Components

Các components được thiết kế để cải thiện trải nghiệm cho người dùng sử dụng assistive technologies.

### VisuallyHidden

Component này hiển thị nội dung chỉ cho screen readers mà không ảnh hưởng đến giao diện.

```tsx
import { VisuallyHidden } from '@/shared/components/a11y';

// Sử dụng
<button>
  <span>×</span>
  <VisuallyHidden>Close dialog</VisuallyHidden>
</button>
```

### AccessibleButton

Button với khả năng tự động xử lý aria-label.

```tsx
import { AccessibleButton } from '@/shared/components/a11y';

// Với aria-label
<AccessibleButton aria-label="Close dialog">×</AccessibleButton>

// Với description (tạo visually hidden text)
<AccessibleButton description="Close dialog">×</AccessibleButton>
```

### AccessibleIconButton

IconButton mở rộng yêu cầu aria-label để đảm bảo accessibility.

```tsx
import { AccessibleIconButton } from '@/shared/components/a11y';
import { CloseIcon } from '@mui/icons-material';

<AccessibleIconButton aria-label="Close dialog">
  <CloseIcon />
</AccessibleIconButton>
```

### SkipLink

Component giúp người dùng keyboard bypass navigation và đi thẳng vào nội dung chính.

```tsx
import { SkipLink } from '@/shared/components/a11y';

// Thêm vào đầu layout
<SkipLink targetId="main-content" />

// Đảm bảo main content có id tương ứng
<main id="main-content">...</main>
```

### AccessibleSection

Wrapper component cho các vùng nội dung với landmarks và ARIA attributes.

```tsx
import { AccessibleSection } from '@/shared/components/a11y';

<AccessibleSection 
  role="navigation"
  ariaLabel="Main Navigation"
>
  {/* Navigation content */}
</AccessibleSection>
```

### AccessiblePage

Component trang với accessibility landmarks và hidden headings.

```tsx
import { AccessiblePage } from '@/shared/components/a11y';

<AccessiblePage 
  title="Dashboard" 
  description="Monitor your key metrics"
>
  {/* Page content */}
</AccessiblePage>
```

### StatusIndicator

Component hiển thị trạng thái với ARIA live regions.

```tsx
import { StatusIndicator } from '@/shared/components/a11y';
import { CheckCircle } from '@mui/icons-material';

<StatusIndicator
  status="success"
  message="Form submitted successfully"
  icon={<CheckCircle />}
/>
```

## Hooks

### useFocusTrap

Hook để giữ focus trong một container cụ thể, hữu ích cho modals.

```tsx
import { useFocusTrap } from '@/shared/hooks/useAccessibility';

function Modal({ isOpen }) {
  const { containerRef, initialFocusRef } = useFocusTrap(isOpen);
  
  return (
    <div ref={containerRef}>
      <button>Cancel</button>
      <button ref={initialFocusRef}>Confirm</button>
    </div>
  );
}
```

### useAnnouncer

Hook để thông báo messages cho screen readers.

```tsx
import { useAnnouncer } from '@/shared/hooks/useAccessibility';

function NotificationSystem() {
  const { announce, AnnouncerElement } = useAnnouncer();
  
  const showNotification = (message) => {
    // Hiển thị UI notification
    // ...
    
    // Announce cho screen readers
    announce(message);
  };
  
  return (
    <>
      <AnnouncerElement />
      {/* UI components */}
    </>
  );
}
```

### usePrefersReducedMotion

Hook để kiểm tra xem người dùng có yêu cầu giảm chuyển động không.

```tsx
import { usePrefersReducedMotion } from '@/shared/hooks/useAccessibility';

function AnimatedComponent() {
  const prefersReducedMotion = usePrefersReducedMotion();
  
  // Chọn animation phù hợp
  const animationProps = prefersReducedMotion
    ? { animation: 'none' }
    : { animation: 'fade 0.3s' };
  
  return <div style={animationProps}>Content</div>;
}
```

### useSkipLink

Hook để xử lý skip link functionality.

```tsx
import { useSkipLink } from '@/shared/hooks/useAccessibility';

function Layout() {
  const { skipToContent } = useSkipLink('main-content');
  
  return (
    <>
      <button onFocus={skipToContent}>Skip to content</button>
      {/* Navigation */}
      <main id="main-content" tabIndex={-1}>
        {/* Content */}
      </main>
    </>
  );
}
```

## Best Practices

1. **Semantics**: Sử dụng các elements HTML đúng mục đích (buttons cho actions, anchors cho links).

2. **Focus management**: Đảm bảo các interactive elements có visible focus indicator và tab order hợp lý.

3. **ARIA**: Sử dụng ARIA chỉ khi cần thiết, ưu tiên HTML nguyên bản khi có thể.

4. **Color contrast**: Đảm bảo text và UI elements có đủ độ tương phản.

5. **Keyboard navigation**: Tất cả chức năng phải hoạt động với bàn phím.

6. **Screen reader testing**: Test ứng dụng với NVDA hoặc VoiceOver.

7. **Forms**: Luôn liên kết labels với form controls.

8. **Errors**: Hiển thị lỗi rõ ràng và accessible.

9. **Dynamic content**: Sử dụng aria-live regions cho nội dung cập nhật động.

10. **Testing**: Chạy jest-axe tests cho các components quan trọng.

## Testing với Jest-Axe

```tsx
import { render, testA11y } from '@/shared/utils/test-utils';

describe('Button', () => {
  it('passes accessibility tests', async () => {
    await testA11y(<Button>Click me</Button>);
  });
});
```

## Resources

- [WCAG 2.1](https://www.w3.org/TR/WCAG21/)
- [WAI-ARIA Practices](https://www.w3.org/TR/wai-aria-practices-1.1/)
- [A11y Project Checklist](https://www.a11yproject.com/checklist/)
- [MDN Accessibility](https://developer.mozilla.org/en-US/docs/Web/Accessibility)
