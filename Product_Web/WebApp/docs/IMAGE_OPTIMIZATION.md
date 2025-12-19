# Hướng dẫn tối ưu hóa hình ảnh trong HD Product Web

## Giới thiệu

Tài liệu này hướng dẫn tối ưu hóa hình ảnh để cải thiện hiệu suất trang web HD Product Web.

## Cấu hình đã triển khai

### 1. Caching trong Service Worker

Dự án đã cấu hình caching cho các hình ảnh trong VitePWA:

```javascript
// vite.config.ts (đã cấu hình)
runtimeCaching: [
  {
    urlPattern: /\.(?:png|jpg|jpeg|svg|gif)$/,
    handler: 'CacheFirst',
    options: {
      cacheName: 'images-cache',
      expiration: {
        maxEntries: 50,
        maxAgeSeconds: 60 * 60 * 24 * 30 // 30 days
      }
    }
  }
]
```

### 2. Inline nhỏ images

Cấu hình để inline các hình ảnh nhỏ hơn 4KB:

```javascript
// vite.config.ts (đã cấu hình)
build: {
  assetsInlineLimit: 4096, // 4KB - files nhỏ hơn sẽ được inline
  // ...
}
```

## Các kỹ thuật tối ưu hóa bạn nên áp dụng

### 1. Sử dụng định dạng hiện đại

Sử dụng WebP thay vì JPG/PNG khi có thể:

```jsx
// Thay vì
<img src="/images/product.jpg" alt="Product" />

// Nên sử dụng
<picture>
  <source srcSet="/images/product.webp" type="image/webp" />
  <source srcSet="/images/product.jpg" type="image/jpeg" /> 
  <img src="/images/product.jpg" alt="Product" />
</picture>
```

### 2. Lazy Loading

Áp dụng lazy loading cho hình ảnh:

```jsx
// Native lazy loading
<img src="/images/product.jpg" alt="Product" loading="lazy" />

// React component với Intersection Observer (khuyến nghị cho hình ảnh quan trọng)
import { LazyImage } from '@/shared/components/ui/LazyImage';

<LazyImage
  src="/images/product.jpg"
  alt="Product"
  placeholder="/images/product-placeholder.jpg"
/>
```

### 3. Responsive Images

Sử dụng srcset và sizes cho hình ảnh responsive:

```jsx
<img 
  src="/images/product-800w.jpg"
  srcSet="
    /images/product-400w.jpg 400w,
    /images/product-800w.jpg 800w,
    /images/product-1200w.jpg 1200w
  "
  sizes="
    (max-width: 600px) 400px,
    (max-width: 1200px) 800px,
    1200px
  "
  alt="Product"
/>
```

### 4. Tối ưu hóa SVG

Sử dụng SVGO để tối ưu SVG:

```bash
npx svgo -f ./src/assets/svg -o ./src/assets/optimized-svg
```

### 5. Image Component

Sử dụng component LazyImage đã được chuẩn bị:

```jsx
import { useState, useEffect } from 'react';

export function LazyImage({
  src,
  alt,
  placeholder,
  width,
  height,
  ...props
}) {
  const [loaded, setLoaded] = useState(false);
  const [imageSrc, setImageSrc] = useState(placeholder || src);

  useEffect(() => {
    if (src === placeholder) return;
    
    const img = new Image();
    img.src = src;
    img.onload = () => {
      setImageSrc(src);
      setLoaded(true);
    };
  }, [src, placeholder]);

  return (
    <img
      src={imageSrc}
      alt={alt}
      className={`transition-opacity duration-300 ${loaded ? 'opacity-100' : 'opacity-50'}`}
      width={width}
      height={height}
      {...props}
    />
  );
}
```

### 6. Tối ưu hóa Images trong Build Pipeline

Thêm script tối ưu hóa images vào quy trình build:

```javascript
// scripts/optimize-images.js
const sharp = require('sharp');
const fs = require('fs');
const path = require('path');
const glob = require('glob');

const QUALITY = 80; // Adjust based on your needs
const FORMAT = 'webp';

async function optimizeImages() {
  const imageFiles = glob.sync('public/**/*.{jpg,jpeg,png}');
  
  for (const filePath of imageFiles) {
    const outputPath = filePath.replace(/\.(jpg|jpeg|png)$/, `.${FORMAT}`);
    
    await sharp(filePath)
      .webp({ quality: QUALITY })
      .toFile(outputPath);
      
    console.log(`Optimized: ${outputPath}`);
  }
}

optimizeImages().catch(console.error);
```

### 7. Tạo nhiều kích thước hình ảnh

```javascript
// scripts/create-responsive-images.js
const sharp = require('sharp');
const fs = require('fs');
const path = require('path');
const glob = require('glob');

const SIZES = [400, 800, 1200];
const QUALITY = 80;
const FORMAT = 'webp';

async function createResponsiveImages() {
  const imageFiles = glob.sync('public/**/*.{jpg,jpeg,png}');
  
  for (const filePath of imageFiles) {
    const ext = path.extname(filePath);
    const basename = path.basename(filePath, ext);
    const dirname = path.dirname(filePath);
    
    for (const size of SIZES) {
      const outputPath = path.join(dirname, `${basename}-${size}w.${FORMAT}`);
      
      await sharp(filePath)
        .resize(size)
        .webp({ quality: QUALITY })
        .toFile(outputPath);
        
      console.log(`Created: ${outputPath} (${size}w)`);
    }
  }
}

createResponsiveImages().catch(console.error);
```

## Best Practices

1. **Tỉ lệ khung hình cố định**: Luôn chỉ định width và height để tránh layout shift.

2. **Sử dụng Blurhash hoặc LQIP**: Cân nhắc sử dụng low-quality image placeholders.

3. **Hình ảnh quan trọng**: Preload hình ảnh quan trọng trên màn hình đầu.

```html
<link rel="preload" as="image" href="/images/hero.webp" />
```

4. **Tối ưu hóa Alt Text**: Đảm bảo tất cả hình ảnh đều có alt text phù hợp.

5. **Sử dụng CDN**: Cân nhắc sử dụng CDN cho assets tĩnh.

## Cài đặt dependencies cần thiết

```bash
npm install sharp --save-dev
```

## Kết luận

Việc tối ưu hóa hình ảnh là một khía cạnh quan trọng để cải thiện hiệu suất web. Các kỹ thuật trên giúp giảm dung lượng tải xuống, cải thiện LCP và tăng tốc độ trang web.
