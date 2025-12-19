export {
  useBaseServiceSearch,
  useBaseServiceDetail,
  useBaseServiceControl,
  useBaseServiceUpsert,
  useBaseServiceDelete,
  useBaseServiceDownloadTemplate,
  useBaseServiceUploadFile,
} from './useBaseServiceQuery'

export { useServiceHooks, type UseServiceHooksProps } from './useServiceHooks'

// Re-export all hooks from this directory
export * from './useBaseServiceQuery'
export * from './useServiceHooks'
