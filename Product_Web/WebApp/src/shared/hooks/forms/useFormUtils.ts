import { useCallback } from 'react';
import { FieldValues, UseFormReturn } from 'react-hook-form';

/**
 * Hook for common form operations
 */
export const useFormUtils = <T extends FieldValues>(form: UseFormReturn<T>) => {
  const { reset, formState, setValue, getValues } = form;

  const resetForm = useCallback((defaultValues?: Partial<T>) => {
    reset(defaultValues as any);
  }, [reset]);

  const populateForm = useCallback((data: Partial<T>) => {
    Object.keys(data).forEach((key) => {
      const value = data[key as keyof T];
      if (value !== undefined) {
        setValue(key as any, value, { shouldDirty: true });
      }
    });
  }, [setValue]);

  const getFormData = useCallback((): T => {
    return getValues();
  }, [getValues]);

  const hasChanges = formState.isDirty;
  const hasErrors = Object.keys(formState.errors).length > 0;
  const isSubmitting = formState.isSubmitting;
  const isValid = formState.isValid;

  return {
    resetForm,
    populateForm,
    getFormData,
    hasChanges,
    hasErrors,
    isSubmitting,
    isValid,
    errors: formState.errors,
  };
};
