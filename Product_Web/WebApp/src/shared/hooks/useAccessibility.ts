import { useRef, useEffect, useCallback, useId, useState } from 'react'

/**
 * Utility hook để kiểm soát focus trap trong modals, drawers, etc.
 * Giữ focus trong một container cụ thể, ngăn việc tab ra ngoài container
 *
 * @param isActive Boolean để enable/disable focus trap
 * @param containerRef Ref đến container element (thường là modal container)
 * @returns Ref đến element cần focus khi container được mở
 */
export function useFocusTrap(isActive: boolean) {
  const containerRef = useRef<HTMLElement>(null)
  const initialFocusRef = useRef<HTMLElement>(null)

  const handleKeyDown = useCallback(
    (event: KeyboardEvent) => {
      if (!isActive || !containerRef.current) return

      // ESC key để close modal
      if (event.key === 'Escape') {
        event.preventDefault()
        return
      }

      // Chỉ xử lý TAB key để trap focus
      if (event.key !== 'Tab') return

      // Lấy tất cả các focusable elements trong container
      const focusableElements = containerRef.current.querySelectorAll(
        'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])'
      ) as NodeListOf<HTMLElement>

      if (focusableElements.length === 0) return

      const firstElement = focusableElements[0]
      const lastElement = focusableElements[focusableElements.length - 1]

      // Shift+Tab => đi ngược
      if (event.shiftKey) {
        // Nếu đang ở element đầu tiên và nhấn Shift+Tab, chuyển sang element cuối cùng
        if (document.activeElement === firstElement) {
          event.preventDefault()
          lastElement?.focus()
        }
      }
      // Tab => đi tiếp
      else {
        // Nếu đang ở element cuối cùng và nhấn Tab, chuyển về element đầu tiên
        if (document.activeElement === lastElement) {
          event.preventDefault()
          firstElement?.focus()
        }
      }
    },
    [isActive]
  )

  useEffect(() => {
    // Khi component mount, lắng nghe keydown event
    document.addEventListener('keydown', handleKeyDown)

    // Cleanup khi component unmount
    return () => {
      document.removeEventListener('keydown', handleKeyDown)
    }
  }, [handleKeyDown])

  // Thiết lập focus khi modal mở
  useEffect(() => {
    if (isActive && initialFocusRef.current) {
      // Focus vào element đã chỉ định
      initialFocusRef.current.focus()
    }

    // Lưu lại element đang có focus trước khi mở modal
    const activeElement = document.activeElement as HTMLElement

    // Restore focus khi modal đóng
    return () => {
      if (isActive && activeElement) {
        activeElement.focus()
      }
    }
  }, [isActive])

  return { containerRef, initialFocusRef }
}

/**
 * Hook để kiểm soát aria-live announcements cho screen readers
 *
 * @param options Options cho announcer
 * @returns Functions để announce messages và announcement ID
 */
export function useAnnouncer(
  options: { politeness?: 'polite' | 'assertive' } = {}
) {
  const { politeness = 'polite' } = options
  const announcerId = useId()

  const announce = useCallback(
    (message: string, newPoliteness?: 'polite' | 'assertive') => {
      const announcer = document.getElementById(announcerId)
      if (!announcer) return

      // Thiết lập politeness level
      announcer.setAttribute('aria-live', newPoliteness || politeness)

      // Xóa nội dung trước khi announce
      announcer.textContent = ''

      // Set timeout để đảm bảo screen reader nhận được thông báo mới
      setTimeout(() => {
        announcer.textContent = message
      }, 50)
    },
    [announcerId, politeness]
  )

  // Định nghĩa kiểu announcerElementProps để tránh JSX trong file TS
  const announcerElementProps = {
    id: announcerId,
    'aria-live': politeness,
    'aria-atomic': 'true',
    style: {
      position: 'absolute',
      width: '1px',
      height: '1px',
      padding: 0,
      overflow: 'hidden',
      clip: 'rect(0, 0, 0, 0)',
      whiteSpace: 'nowrap',
      border: 0,
    },
  }

  return {
    announce,
    announcerId,
    announcerElementProps,
  }
}

/**
 * Hook để theo dõi media queries về reduced motion preference
 * Hữu ích cho việc tắt animations khi người dùng không muốn chúng
 */
export function usePrefersReducedMotion() {
  const [prefersReducedMotion, setPrefersReducedMotion] = useState(
    () => window.matchMedia('(prefers-reduced-motion: reduce)').matches
  )

  useEffect(() => {
    const mediaQuery = window.matchMedia('(prefers-reduced-motion: reduce)')

    // Hàm listener để cập nhật state khi preference thay đổi
    const handleChange = (event: MediaQueryListEvent) => {
      setPrefersReducedMotion(event.matches)
    }

    // Add event listener
    if (mediaQuery.addEventListener) {
      mediaQuery.addEventListener('change', handleChange)
    } else {
      // Fallback cho older browsers
      mediaQuery.addListener(handleChange)
    }

    // Khởi tạo state ban đầu
    setPrefersReducedMotion(mediaQuery.matches)

    // Cleanup
    return () => {
      if (mediaQuery.removeEventListener) {
        mediaQuery.removeEventListener('change', handleChange)
      } else {
        // Fallback cho older browsers
        mediaQuery.removeListener(handleChange)
      }
    }
  }, [])

  return prefersReducedMotion
}

/**
 * Hook để dùng cho SkipLinks
 * Giúp người dùng keyboard có thể bypass navigation và đi thẳng vào content
 */
export function useSkipLink(contentId: string) {
  const skipToContent = useCallback(() => {
    const contentElement = document.getElementById(contentId)
    if (contentElement) {
      contentElement.focus()
      contentElement.scrollIntoView()
    }
  }, [contentId])

  return { skipToContent }
}
