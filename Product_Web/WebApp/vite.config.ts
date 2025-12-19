/**
 * @file vite.config.ts
 * @description Cấu hình Vite cho dự án HD Product WebReact
 *
 * File cấu hình này thiết lập môi trường build, dev server, và các plugin
 * cần thiết để tối ưu hóa ứng dụng React trong cả môi trường development và production.
 *
 * @author HD Product Team
 * @version 1.0.0
 */

import { defineConfig, splitVendorChunkPlugin, loadEnv } from 'vite'
import react from '@vitejs/plugin-react-swc' // Plugin React với SWC (thay thế Babel nhanh hơn)
import { resolve } from 'path' // Xử lý đường dẫn
import AutoImport from 'unplugin-auto-import/vite' // Tự động import các thư viện phổ biến
import { checker } from 'vite-plugin-checker' // Kiểm tra TypeScript/ESLint
import { compression } from 'vite-plugin-compression2' // Nén bundle files
import { VitePWA } from 'vite-plugin-pwa' // Progressive Web App support
import { visualizer } from 'rollup-plugin-visualizer' // Phân tích kích thước bundle
import path from 'path'

// Tham khảo: https://vitejs.dev/config/
/**
 * Cấu hình chính của Vite
 * @param {Object} options - Các options được Vite truyền vào
 * @param {string} options.mode - Chế độ build (development, production, test)
 * @param {string} options.command - Lệnh đang chạy (serve hoặc build)
 */
export default defineConfig(({ mode, command }) => {
  // Load env file dựa trên `mode` trong thư mục hiện tại
  // Cho phép sử dụng các biến môi trường từ file .env, .env.development, .env.production
  const env = loadEnv(mode, process.cwd())

  // Flag kiểm tra môi trường production - được sử dụng xuyên suốt cấu hình
  const isProd = mode === 'production'

  // Flag kiểm tra có phân tích bundle size hay không (kích hoạt bởi biến môi trường)
  const isAnalyze = process.env.ANALYZE === 'true'

  console.log(`Building for ${mode} mode. Command: ${command}`)

  return {
    /**
     * Danh sách các plugins Vite được sử dụng
     * Plugins được sắp xếp theo thứ tự ưu tiên và tác động
     */
    plugins: [
      /**
       * Plugin React SWC - thay thế cho Babel với hiệu năng cao hơn
       * Được tối ưu cho TypeScript và JSX transform
       * @see https://github.com/vitejs/vite-plugin-react-swc
       */
      react({
        // SWC tối ưu với plugin emotion cho styled components
        plugins: [['@swc/plugin-emotion', {}]],
      }),

      /**
       * Tách vendor chunks tự động
       * Giúp phân chia code từ node_modules thành chunk riêng biệt
       * Cải thiện caching và tối ưu loading
       */
      splitVendorChunkPlugin(), // Tách vendor chunks
      AutoImport({
        imports: [
          'react',
          'react-router-dom',
          {
            'react-i18next': ['useTranslation'],
            zustand: ['create'],
            '@tanstack/react-query': [
              'useQuery',
              'useMutation',
              'useQueryClient',
              'useInfiniteQuery',
            ],
          },
        ],
        dts: true,
        eslintrc: {
          enabled: true,
          filepath: './.eslintrc-auto-import.json',
          globalsPropValue: true,
        },
      }),
      /**
       * Kiểm tra TypeScript trong quá trình phát triển
       * Hiển thị lỗi TypeScript trực tiếp trong terminal và trình duyệt
       * ESLint bị tắt do không tương thích với ESLint v9
       * @see https://github.com/fi3ework/vite-plugin-checker
       */
      !isProd &&
        checker({
          typescript: true,
          // ESLint được tắt do vấn đề tương thích với ESLint v9
          // Thay vào đó, sử dụng ESLint CLI hoặc VS Code extension cho linting
          enableBuild: false, // Tắt check trong quá trình build,
          overlay: false
        }),

      // Debug plugin (chỉ trong môi trường development và khi debug được bật)
      !isProd &&
        env.VITE_DEBUG_MODE === 'true' && {
          name: 'vite-plugin-debug',
          configResolved(config) {
            console.log(`[DEBUG] Vite config resolved. Mode: ${config.mode}`)
          },
          transform(code, id) {
            if (id.includes('src/main.tsx')) {
              console.log(`[DEBUG] Transforming entry point: ${id}`)
            }
            return null
          },
        },
      /**
       * Nén file sử dụng thuật toán gzip
       * Giảm kích thước file khi truyền qua mạng, tăng tốc tải trang
       * @see https://github.com/nonzzz/vite-plugin-compression
       */
      compression({
        algorithm: 'gzip',
        exclude: [/\.(br)$ /, /\.(gz)$/],
      }),

      /**
       * Nén file sử dụng thuật toán Brotli (hiệu quả hơn gzip)
       * Cho phép nén tốt hơn, giảm thêm kích thước file
       */
      compression({
        algorithm: 'brotliCompress',
        exclude: [/\.(br)$ /, /\.(gz)$/],
      }),
      /**
       * Progressive Web App (PWA) plugin
       * Thêm service worker và manifest để biến ứng dụng thành PWA
       * Cho phép cài đặt, hoạt động offline và nhiều tính năng của native app
       * @see https://vite-pwa-org.netlify.app/
       */
      VitePWA({
        registerType: 'autoUpdate',
        workbox: {
          globPatterns: ['**/*.{js,css,html,ico,png,svg}'],
          // Cấu hình thêm cho Workbox
          runtimeCaching: [
            {
              urlPattern: /^https:\/\/fonts\.googleapis\.com\/.*/i,
              handler: 'CacheFirst',
              options: {
                cacheName: 'google-fonts-cache',
                expiration: {
                  maxEntries: 10,
                  maxAgeSeconds: 60 * 60 * 24 * 365, // <== 365 days
                },
                cacheableResponse: {
                  statuses: [0, 200],
                },
              },
            },
            {
              urlPattern: /^https:\/\/fonts\.gstatic\.com\/.*/i,
              handler: 'CacheFirst',
              options: {
                cacheName: 'gstatic-fonts-cache',
                expiration: {
                  maxEntries: 10,
                  maxAgeSeconds: 60 * 60 * 24 * 365, // <== 365 days
                },
                cacheableResponse: {
                  statuses: [0, 200],
                },
              },
            },
            {
              urlPattern: /\.(?:png|jpg|jpeg|svg|gif)$/,
              handler: 'CacheFirst',
              options: {
                cacheName: 'images-cache',
                expiration: {
                  maxEntries: 50,
                  maxAgeSeconds: 60 * 60 * 24 * 30, // 30 days
                },
              },
            },
          ],
        },
        includeAssets: [
          'favicon.ico',
          'apple-touch-icon.png',
          'masked-icon.svg',
        ],
        manifest: {
          name: 'HD Product Management',
          short_name: 'HD Product',
          description: 'HD Product Management System',
          theme_color: '#ffffff',
          icons: [
            {
              src: 'pwa-192x192.png',
              sizes: '192x192',
              type: 'image/png',
            },
            {
              src: 'pwa-512x512.png',
              sizes: '512x512',
              type: 'image/png',
            },
          ],
        },
      }),
      /**
       * Visualizer plugin - phân tích kích thước bundle
       * Tạo báo cáo trực quan về kích thước và thành phần của bundle
       * Chỉ chạy khi biến môi trường ANALYZE=true
       * @see https://github.com/btd/rollup-plugin-visualizer
       */
      isAnalyze &&
        visualizer({
          filename: 'dist/stats.html',
          open: !process.env.CI,
          gzipSize: true,
          brotliSize: true,
          template: 'treemap', // Hoặc 'sunburst', 'network'
          sourcemap: true,
          projectRoot: process.cwd(),
        }),
    ],
    /**
     * Cấu hình giải quyết đường dẫn import
     * Thêm các alias để rút gọn đường dẫn import trong code
     * Ví dụ: import Button from '@shared/components/Button' thay vì '../../../shared/components/Button'
     */
    resolve: {
      alias: {
        '@': resolve(__dirname, './src'),
        '@app': resolve(__dirname, './src/app'),
        '@shared': resolve(__dirname, './src/shared'),
        '@features': resolve(__dirname, './src/features'),
      },
    },
    server: {
      port: parseInt(env.VITE_API_PORT || '3000'),
      host: true,
      open: true,
      hmr: {
        overlay: env.VITE_ERROR_OVERLAY === 'true', // Sử dụng biến môi trường để kiểm soát error overlay
      },
      proxy: !isProd
        ? {
            // Proxy API requests trong môi trường development
            '/api': {
              target: env.VITE_API_BASE_URL || 'http://localhost:5000',
              changeOrigin: true,
              rewrite: path => path.replace(/^\/api/, ''),
              configure: proxy => {
                proxy.on('error', err => {
                  console.log('Proxy error:', err)
                })
              },
            },
          }
        : undefined,
      // Health check endpoint
      middlewares: [
        function healthCheck(req: any, res: any, next: any) {
          if (req.url === '/health') {
            res.statusCode = 200
            res.end(
              JSON.stringify({
                status: 'ok',
                version: process.env.npm_package_version,
                environment: mode,
                timestamp: new Date().toISOString(),
              })
            )
            return
          }
          next()
        },
      ],
    },
    /**
     * Cấu hình build output
     * Kiểm soát cách code được biên dịch, tối ưu và đóng gói
     * @see https://vitejs.dev/config/build-options.html
     */
    build: {
      // Cấu hình target browsers - production nhắm tới các trình duyệt đã hỗ trợ ES2020
      // Dev mode dùng esnext để tận dụng tính năng mới nhất của JS
      target: isProd
        ? ['es2020', 'edge88', 'firefox78', 'chrome87', 'safari13']
        : 'esnext',
      // Sử dụng terser cho production để minify tối ưu hơn, esbuild nhanh hơn cho dev
      minify: isProd ? 'terser' : 'esbuild',
      // Source maps - bật trong dev mode hoặc khi biến môi trường chỉ định
      sourcemap: !isProd || env.VITE_ENABLE_SOURCEMAPS === 'true',
      assetsInlineLimit: 4096, // 4KB - files nhỏ hơn sẽ được inline
      cssCodeSplit: true,
      reportCompressedSize: false, // Tăng tốc độ build
      terserOptions: isProd
        ? {
            compress: {
              drop_console: true,
              drop_debugger: false,
              pure_funcs: ['console.log', 'console.debug', 'console.info'],
            },
          }
        : undefined,
      /**
       * Cấu hình Rollup tùy chỉnh - cho phép điều chỉnh các cài đặt đóng gói cao cấp
       * @see https://rollupjs.org/guide/en/#options
       */
      rollupOptions: {
        output: {
          /**
           * Chiến lược tách chunks thủ công
           * Cho phép điều chỉnh chi tiết cách code được chia thành các file riêng biệt
           * Cải thiện hiệu suất tải trang và tối ưu caching
           */
          manualChunks: id => {
            // Các thư viện lớn cần tách riêng
            if (id.includes('node_modules')) {
              if (
                id.includes('react') ||
                id.includes('scheduler') ||
                id.includes('react-dom')
              ) {
                return 'vendor-react'
              }

              if (id.includes('@mui')) {
                return 'vendor-mui'
              }

              if (id.includes('@tanstack/react-query')) {
                return 'vendor-query'
              }

              if (
                id.includes('axios') ||
                id.includes('use-dehydrated-state') ||
                id.includes('zod')
              ) {
                return 'vendor-api'
              }

              if (id.includes('i18next') || id.includes('react-i18next')) {
                return 'vendor-i18n'
              }

              if (id.includes('recharts') || id.includes('d3')) {
                return 'vendor-charts'
              }

              if (
                id.includes('date-fns') ||
                id.includes('dayjs') ||
                id.includes('moment')
              ) {
                return 'vendor-date'
              }

              if (
                id.includes('lodash') ||
                id.includes('crypto-js') ||
                id.includes('uuid')
              ) {
                return 'vendor-utils'
              }

              // Tất cả các node_modules khác
              return 'vendor-others'
            }

            // Tách code theo features
            if (id.includes('/features/auth/')) {
              return 'feature-auth'
            }

            if (id.includes('/features/dashboard/')) {
              return 'feature-dashboard'
            }

            if (id.includes('/features/master/')) {
              return 'feature-master'
            }

            // Tách shared components và utilities
            if (id.includes('/shared/components/')) {
              return 'ui-components'
            }

            if (id.includes('/shared/lib/') || id.includes('/shared/utils/')) {
              return 'ui-utils'
            }
          },
          // Cấu hình format tên files đầu ra với cache busting tối ưu
          entryFileNames: isProd
            ? 'assets/[name].[hash].js'
            : 'assets/[name].js',
          chunkFileNames: isProd
            ? 'assets/[name].[hash].js'
            : 'assets/[name].js',
          assetFileNames: assetInfo => {
            if (assetInfo.name) {
              const info = assetInfo.name.split('.')
              let extType = info[info.length - 1]

              if (/png|jpe?g|svg|gif|tiff|bmp|ico/i.test(extType)) {
                extType = 'img'
              } else if (/woff|woff2|eot|ttf|otf/i.test(extType)) {
                extType = 'fonts'
              } else if (/css/i.test(extType)) {
                // Separate directory for CSS
                extType = 'styles'
              }

              return isProd
                ? `assets/${extType}/[name].[hash][extname]`
                : `assets/${extType}/[name][extname]`
            }
            return isProd
              ? 'assets/[name].[hash][extname]'
              : 'assets/[name][extname]'
          },
        },
      },
      chunkSizeWarningLimit: 1000,
    },
    /**
     * Cấu hình tối ưu hóa dependencies
     * Xác định các thư viện cần được tối ưu hóa trước trong quá trình phát triển
     * Giúp cải thiện thời gian khởi động và hot module replacement
     * @see https://vitejs.dev/config/dep-optimization-options.html
     */
    optimizeDeps: {
      include: [
        'react',
        'react-dom',
        'react-router-dom',
        '@mui/material',
        '@mui/icons-material',
        '@tanstack/react-query',
        'zustand',
        'axios',
        'i18next',
        'react-i18next',
        // Thêm các thư viện cốt lõi thường được sử dụng
        '@emotion/react',
        '@emotion/styled',
        '@mui/system',
        '@hookform/resolvers/zod',
        'zod',
        'date-fns',
        'immer',
        'react-hook-form',
      ],
      // Tối ưu hóa dependencies trong dev mode
      esbuildOptions: {
        target: 'esnext',
        // Define JSX và các options khác
        define: {
          'process.env.NODE_ENV': JSON.stringify(mode),
        },
        // Bật JSX tối ưu
        jsx: 'automatic',
        // Đảm bảo vendor code được bundle đúng
        keepNames: true,
      },
    },
    define: {
      __APP_VERSION__: JSON.stringify(process.env.npm_package_version),
      __BUILD_DATE__: JSON.stringify(new Date().toISOString()),
      __COMMIT_HASH__: JSON.stringify(process.env.COMMIT_HASH || 'development'),
      __DEV_MODE__: JSON.stringify(!isProd),
      // Thêm các biến môi trường quan trọng để dùng trong ứng dụng
      'import.meta.env.APP_VERSION': JSON.stringify(
        process.env.npm_package_version
      ),
      'import.meta.env.BUILD_DATE': JSON.stringify(new Date().toISOString()),
    },

    // Bổ sung thông tin ứng dụng
    appType: 'spa', // single-page application

    // Tối ưu CSS
    css: {
      devSourcemap: !isProd,
      preprocessorOptions: {
        // scss/less options nếu dùng
      },
    },
  }
})
