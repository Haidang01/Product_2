// import { useState } from 'react'
// import { useModals, useFormState, useLoadingState } from './useUIState'
// import { toast } from 'sonner'
// import { useTranslation } from 'react-i18next'

// /**
//  * Comprehensive Page Manager Hook cho các trang CRUD
//  * Tích hợp sẵn: modals, form state, loading, common actions
//  *
//  * @example
//  * const page = usePageManager({
//  *   modals: ['add', 'edit', 'upload', 'search'],
//  *   mutations: { upsert: upsertMutation, delete: deleteMutation }
//  * })
//  */
// interface UsePageManagerOptions {
//   modals: string[]
//   mutations?: {
//     upsert?: any
//     delete?: any
//     upload?: any
//     [key: string]: any
//   }
//   onSuccess?: {
//     upsert?: () => void
//     delete?: () => void
//     upload?: () => void
//     [key: string]: (() => void) | undefined
//   }
// }

// export const usePageManager = (options: UsePageManagerOptions) => {
//   const { t } = useTranslation()
//   const { modals, mutations = {}, onSuccess = {} } = options

//   // State managers
//   const modal = useModals(modals)
//   const form = useFormState()
//   const loading = useLoadingState()

//   // Pagination state
//   const [pagination, setPagination] = useState({
//     pageIndex: 0,
//     pageSize: 10
//   })

//   // Search criteria
//   const [searchCriteria, setSearchCriteria] = useState<Record<string, any>>({})

//   // Common actions
//   const actions = {
//     // Open form modal (add/edit)
//     openForm: (id?: string, data?: any, fields?: any[]) => {
//       const isEdit = !!id
//       form.setForm(id || null, data, fields)
//       modal.open(isEdit ? 'edit' : 'add')
//     },

//     // Close form and reset
//     closeForm: () => {
//       modal.close('add')
//       modal.close('edit')
//       form.reset()
//     },

//     // Handle upsert with mutation
//     handleUpsert: async (data: any) => {
//       if (!mutations.upsert) return

//       mutations.upsert.mutate(
//         { ...data, id: form.selectedId || '0' },
//         {
//           onSuccess: () => {
//             actions.closeForm()
//             onSuccess.upsert?.()
//             toast.success(t('message.save_success'))
//           },
//           onError: () => {
//             toast.error(t('message.save_error'))
//           }
//         }
//       )
//     },

//     // Handle delete with confirmation
//     handleDelete: (id: string) => {
//       if (!mutations.delete) return

//       // Sweet Alert confirmation
//       const { showSweetAlert } = require('@/shared/utils')
//       showSweetAlert({
//         title: t('alert.are_you_sure'),
//         text: t('alert.cannot_undo'),
//         icon: 'warning',
//         confirmButtonText: t('alert.confirm_delete'),
//         cancelButtonText: t('alert.cancel_delete'),
//         onConfirm: () => {
//           mutations.delete.mutate([id], {
//             onSuccess: () => {
//               onSuccess.delete?.()
//               toast.success(t('message.delete_success'))
//             },
//             onError: () => {
//               toast.error(t('message.delete_error'))
//             }
//           })
//         }
//       })
//     },

//     // Handle upload
//     handleUpload: async (file: File, uploadType = 'upload') => {
//       if (!mutations.upload || !file) return

//       const { fileToBase64 } = require('@/shared/utils')
//       const base64Data = await fileToBase64(file)

//       mutations.upload.mutate(base64Data, {
//         onSuccess: () => {
//           modal.close(uploadType)
//           onSuccess.upload?.()
//           toast.success(t('message.upload_success'))
//         },
//         onError: () => {
//           toast.error(t('message.upload_error'))
//         }
//       })
//     }
//   }

//   return {
//     // State
//     modal,
//     form,
//     loading,
//     pagination,
//     setPagination,
//     searchCriteria,
//     setSearchCriteria,

//     // Actions
//     ...actions
//   }
// }
