import Swal from 'sweetalert2'

export interface SweetAlertOptions {
  title: string
  text?: string
  icon?: 'success' | 'error' | 'warning' | 'info' | 'question'
  confirmButtonText?: string
  cancelButtonText?: string
  onConfirm?: () => void | Promise<void>
  onCancel?: () => void
  showCancelButton?: boolean
}

/**
 * Show a SweetAlert2 dialog
 */
export const showSweetAlert = async ({
  title,
  text,
  icon = 'info',
  confirmButtonText = 'OK',
  cancelButtonText = 'Cancel',
  onConfirm,
  onCancel,
  showCancelButton = true,
}: SweetAlertOptions) => {
  const result = await Swal.fire({
    title,
    text,
    icon,
    showCancelButton,
    confirmButtonText,
    cancelButtonText,
    confirmButtonColor: '#3085d6',
    cancelButtonColor: '#d33',
    reverseButtons: true,
  })

  if (result.isConfirmed && onConfirm) {
    await onConfirm()
  } else if (result.isDismissed && onCancel) {
    onCancel()
  }

  return result
}

/**
 * Show a simple success message
 */
export const showSuccessAlert = (title: string, text?: string) => {
  return Swal.fire({
    title,
    text,
    icon: 'success',
    confirmButtonText: 'OK',
  })
}

/**
 * Show a simple error message
 */
export const showErrorAlert = (title: string, text?: string) => {
  return Swal.fire({
    title,
    text,
    icon: 'error',
    confirmButtonText: 'OK',
  })
}

/**
 * Show a confirmation dialog
 */
export const showConfirmAlert = async (
  title: string,
  text?: string,
  onConfirm?: () => void | Promise<void>
) => {
  const result = await Swal.fire({
    title,
    text,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Yes',
    cancelButtonText: 'No',
    confirmButtonColor: '#3085d6',
    cancelButtonColor: '#d33',
  })

  if (result.isConfirmed && onConfirm) {
    await onConfirm()
  }

  return result.isConfirmed
}
