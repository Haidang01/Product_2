// import { useQuery } from '@tanstack/react-query'
// import { useMemo } from 'react'
// import _ from 'lodash'
// import { commonService } from '@/shared/api/services'

// /**
//  * Main hook for page control configuration
//  * Provides table columns, form controls, loading, and error states
//  */
// export const usePageControl = (screenCode: string, enabled: boolean = true) => {
//   // Fetch control data
//   const {
//     data: controlData,
//     isLoading,
//     error,
//     refetch,
//   } = useQuery({
//     queryKey: ['systemControl', screenCode],
//     queryFn: () => commonService.getControl(screenCode),
//     enabled: enabled && !!screenCode,
//     staleTime: 5 * 60 * 1000, // 5 minutes
//     gcTime: 10 * 60 * 1000, // 10 minutes
//     retry: 3,
//     retryDelay: attemptIndex => Math.min(1000 * 2 ** attemptIndex, 30000),
//   })

//   const viewColumns = useMemo((): Record<string, any>[] => {
//     if (!controlData?.listColumnView) return []

//     return (
//       controlData.listColumnView.map((x: any) => ({
//         accessorKey: x.columnCode as string,
//         header: x.columnName as string,
//         width: x.columnSize as number,
//         align: x.columnStyle as string,
//         type: x.columnInputType as string,
//         searchVisible: x.searchVisible as boolean,
//         hide: x.hidden as boolean,
//       })) || []
//     )
//   }, [controlData])

//   // Generate select options for search section
//   const searchOptions =
//     viewColumns
//       ?.filter(x => x.searchVisible || x.searchVisible === undefined)
//       ?.map(x => ({
//         label: x.header as string,
//         value: _.capitalize(x.accessorKey as string),
//         type: x.type as string,
//       })) || []

//   // Generate form controls for create/edit
//   // const formControls = useMemo(() => {
//   //   if (!controlData?.listControl) return []

//   //   return controlData.listControl.map((control: any) => ({
//   //     name: control.fieldName,
//   //     label: control.label,
//   //     type: control.type || 'text',
//   //     required: control.required ?? false,
//   //     options: control.options || [],
//   //     validation: control.validation || [],
//   //     defaultValue: control.defaultValue,
//   //     placeholder: control.placeholder,
//   //     disabled: control.disabled ?? false,
//   //     visible: control.visible ?? true,
//   //   })).filter((control: any) => control.visible)
//   // }, [controlData])

//   // // Generate search fields (non-textarea, visible fields)
//   // const searchFields = useMemo(() => {
//   //   return formControls.filter((control: any) =>
//   //     control.type !== 'textarea' && control.visible
//   //   ).map((control: any) => ({
//   //     ...control,
//   //     required: false, // Search fields are not required
//   //   }))
//   // }, [formControls])

//   return {
//     // Raw data
//     controlData,

//     // Loading and error states
//     isLoading,
//     error,
//     refetch,

//     // Table columns
//     viewColumns,
//     searchOptions,
//     // Form controls
//     // formControls,
//     // searchFields,

//     // Helper data
//     hasData: !!controlData,
//     columnCount: viewColumns.length,
//     // controlCount: formControls.length,
//   }
// }
