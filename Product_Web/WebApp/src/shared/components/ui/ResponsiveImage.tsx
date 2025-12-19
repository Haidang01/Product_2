import { memo } from 'react'

interface ImageSourceProps {
  /**
   * URL cơ bản của hình ảnh
   */
  src: string
  /**
   * Tên file không bao gồm phần mở rộng
   */
  filename: string
  /**
   * Các kích thước cần tạo (px)
   */
  sizes?: number[]
  /**
   * Định dạng ưu tiên
   */
  formats?: ('webp' | 'avif' | 'jpg' | 'png')[]
  /**
   * Alt text cho accessibility
   */
  alt: string
  /**
   * Kích thước hiển thị media queries
   */
  mediaSizes?: string
  /**
   * Thuộc tính loading (eager hoặc lazy)
   */
  loading?: 'eager' | 'lazy'
  /**
   * Thuộc tính className
   */
  className?: string
  /**
   * Chiều rộng của hình ảnh
   */
  width?: number
  /**
   * Chiều cao của hình ảnh
   */
  height?: number
}

/**
 * Component ResponsiveImage cung cấp hình ảnh responsive với nhiều kích thước và định dạng
 */
export const ResponsiveImage = memo(
  ({
    src,
    filename,
    sizes = [400, 800, 1200],
    formats = ['webp', 'jpg'],
    alt,
    mediaSizes = '(max-width: 600px) 400px, (max-width: 1200px) 800px, 1200px',
    loading = 'lazy',
    className,
    width,
    height,
  }: ImageSourceProps) => {
    // Lấy phần directory path từ src
    const basePath = src.substring(0, src.lastIndexOf('/') + 1)

    return (
      <picture>
        {/* Generate các source với định dạng hiện đại */}
        {formats.map(format => {
          if (format === 'jpg' || format === 'png') return null // Skip jpg/png cho source, chỉ dùng cho fallback

          return (
            <source
              key={format}
              type={`image/${format}`}
              srcSet={sizes
                .map(
                  size => `${basePath}${filename}-${size}w.${format} ${size}w`
                )
                .join(', ')}
              sizes={mediaSizes}
            />
          )
        })}

        {/* Fallback image */}
        <img
          src={src} // Original source as fallback
          srcSet={sizes
            .map(size => `${basePath}${filename}-${size}w.jpg ${size}w`)
            .join(', ')}
          sizes={mediaSizes}
          alt={alt}
          loading={loading}
          className={className}
          width={width}
          height={height}
        />
      </picture>
    )
  }
)

ResponsiveImage.displayName = 'ResponsiveImage'
