import { useState, useEffect, useCallback } from 'react';
import { AxiosResponse, AxiosError } from 'axios';

// Type for API error response
interface ApiErrorResponse {
  message?: string;
  error?: string;
  details?: string;
}

interface UseApiState<T> {
  data: T | null;
  loading: boolean;
  error: string | null;
}

interface UseApiOptions {
  immediate?: boolean;
  onSuccess?: (data: any) => void;
  onError?: (error: AxiosError) => void;
}

/**
 * Custom hook for API calls with loading, error, and data state management
 */
export function useApi<T = any>(
  apiFunction: (...args: any[]) => Promise<AxiosResponse<T>>,
  options: UseApiOptions = {}
) {
  const { immediate = false, onSuccess, onError } = options;

  const [state, setState] = useState<UseApiState<T>>({
    data: null,
    loading: false,
    error: null,
  });

  const execute = useCallback(
    async (...args: any[]) => {
      setState(prev => ({ ...prev, loading: true, error: null }));

      try {
        const response = await apiFunction(...args);
        const data = response.data;

        setState({
          data,
          loading: false,
          error: null,
        });

        if (onSuccess) {
          onSuccess(data);
        }

        return { data, error: null };
      } catch (error) {
        const axiosError = error as AxiosError<ApiErrorResponse>;
        const errorData = axiosError.response?.data;
        const errorMessage = errorData?.message || 
                           errorData?.error || 
                           axiosError.message || 
                           'An unexpected error occurred';

        setState({
          data: null,
          loading: false,
          error: errorMessage,
        });

        if (onError) {
          onError(axiosError);
        }

        return { data: null, error: axiosError };
      }
    },
    [apiFunction, onSuccess, onError]
  );

  const reset = useCallback(() => {
    setState({
      data: null,
      loading: false,
      error: null,
    });
  }, []);

  // Execute immediately if requested
  useEffect(() => {
    if (immediate) {
      execute();
    }
  }, [execute, immediate]);

  return {
    ...state,
    execute,
    reset,
  };
}

/**
 * Hook for managing multiple API states
 */
export function useApiStates() {
  const [states, setStates] = useState<Record<string, UseApiState<any>>>({});

  const setApiState = useCallback((key: string, state: Partial<UseApiState<any>>) => {
    setStates(prev => ({
      ...prev,
      [key]: {
        data: null,
        loading: false,
        error: null,
        ...prev[key],
        ...state,
      },
    }));
  }, []);

  const getApiState = useCallback((key: string): UseApiState<any> => {
    return states[key] || { data: null, loading: false, error: null };
  }, [states]);

  const resetApiState = useCallback((key: string) => {
    setStates(prev => ({
      ...prev,
      [key]: { data: null, loading: false, error: null },
    }));
  }, []);

  const resetAllStates = useCallback(() => {
    setStates({});
  }, []);

  return {
    setApiState,
    getApiState,
    resetApiState,
    resetAllStates,
    states,
  };
}
