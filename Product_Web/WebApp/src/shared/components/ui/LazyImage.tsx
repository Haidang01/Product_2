import { useState, useEffect, ImgHTMLAttributes } from 'react'
import { Box, Skeleton } from '@mui/material'

export interface LazyImageProps extends ImgHTMLAttributes<HTMLImageElement> {
  /**
   * URL của hình ảnh
   */
  src: string
  /**
   * URL của placeholder hiển thị khi hình ảnh đang tải
   */
  placeholder?: string
  /**
   * Chiều rộng của hình ảnh
   */
  width?: string | number
  /**
   * Chiều cao của hình ảnh
   */
  height?: string | number
  /**
   * Alt text cho accessibility
   */
  alt: string
  /**
   * Có sử dụng skeleton placeholder không
   */
  useSkeleton?: boolean
  /**
   * Tỉ lệ khung hình cho placeholder (ví dụ: '16:9' hoặc '4:3')
   */
  aspectRatio?: string
  /**
   * Options cho blur loading effect
   */
  blurOptions?: {
    /**
     * Blur amount khi loading (px)
     */
    blur?: number
    /**
     * Transition duration (ms)
     */
    transitionDuration?: number
  }
}

/**
 * Component LazyImage cung cấp lazy loading cho hình ảnh với placeholder và hiệu ứng loading
 */
export function LazyImage({
  src,
  placeholder,
  alt,
  width,
  height,
  useSkeleton = false,
  aspectRatio,
  blurOptions = { blur: 10, transitionDuration: 300 },
  className,
  ...props
}: LazyImageProps) {
  const [loaded, setLoaded] = useState(false)
  const [imageSrc, setImageSrc] = useState(placeholder || '')
  const [error, setError] = useState(false)

  useEffect(() => {
    // Reset states khi src thay đổi
    setLoaded(false)
    setError(false)

    if (!src) {
      setError(true)
      return
    }

    // Nếu src và placeholder giống nhau, không cần preload
    if (src === placeholder) {
      setImageSrc(src)
      setLoaded(true)
      return
    }

    const img = new Image()
    img.src = src

    img.onload = () => {
      setImageSrc(src)
      setLoaded(true)
    }

    img.onerror = () => {
      setError(true)
    }

    // Cleanup
    return () => {
      img.onload = null
      img.onerror = null
    }
  }, [src, placeholder])

  // Render skeleton placeholder khi đang loading
  if (useSkeleton && !loaded && !error) {
    return (
      <Skeleton
        variant='rectangular'
        width={width || '100%'}
        height={height || '100%'}
        sx={{
          aspectRatio: aspectRatio ? aspectRatio.replace(':', '/') : undefined,
        }}
      />
    )
  }

  // Nếu có lỗi, hiển thị placeholder nếu có
  if (error) {
    return placeholder ? (
      <img
        src={placeholder}
        alt={alt}
        width={width}
        height={height}
        className={className}
        {...props}
      />
    ) : (
      <Box
        width={width || '100%'}
        height={height || '100%'}
        sx={{
          aspectRatio: aspectRatio ? aspectRatio.replace(':', '/') : undefined,
          bgcolor: 'action.disabledBackground',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
        }}
      >
        {alt || 'Image not found'}
      </Box>
    )
  }

  // Render hình ảnh với transition effect
  return (
    <img
      src={imageSrc || placeholder}
      alt={alt}
      width={width}
      height={height}
      loading='lazy'
      className={`transition-opacity ${className || ''}`}
      style={{
        opacity: loaded ? 1 : 0.5,
        filter: loaded ? 'none' : `blur(${blurOptions.blur}px)`,
        transition: `opacity ${blurOptions.transitionDuration}ms ease-in-out, filter ${blurOptions.transitionDuration}ms ease-in-out`,
        ...(aspectRatio && {
          aspectRatio: aspectRatio.replace(':', '/'),
        }),
        ...props.style,
      }}
      onLoad={() => setLoaded(true)}
      {...props}
    />
  )
}
