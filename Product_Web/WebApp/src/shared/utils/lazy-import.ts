import { ComponentType, lazy } from 'react'

/**
 * Tiện ích để import lazy và dynamic với type-safety
 * @param factory Function import dynamic cho component
 * @param name Tên của component trong module (mặc định là 'default')
 * @returns Component được import lazy
 */
export function lazyImport<
  T extends ComponentType<any>,
  I extends { [K2 in K]: T },
  K extends keyof I,
>(factory: () => Promise<I>, name: K): I {
  return Object.create({
    [name]: lazy(() => factory().then(module => ({ default: module[name] }))),
  })
}

/**
 * Tiện ích để import lazy module hoàn chỉnh
 * @param factory Function import dynamic cho module
 * @returns Module được import lazy
 */
export function lazyModule<T>(factory: () => Promise<{ default: T }>): T {
  // @ts-ignore - Lazy import trả về Component
  return lazy(factory)
}

/**
 * Tạo chunk name mã hóa cho các module
 * @param chunkName Tên chunk
 * @returns Factory function với comment magic cho webpack/vite
 */
export const createChunkName =
  (chunkName: string) =>
  <T>() =>
    import(
     `../../features/${chunkName}/index.ts`
    ).then(m => m as T)
