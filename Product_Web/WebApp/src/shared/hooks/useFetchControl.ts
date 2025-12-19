import { useQuery } from '@tanstack/react-query'
import { commonService } from '../api/services'

/**
 * Hook để lấy cấu hình control cho các màn hình
 * @param screenCode - Mã màn hình cần lấy cấu hình
 */
const useFetchControl = (screenCode: string) => {
  return useQuery({
    queryKey: [`control-${screenCode}`],
    queryFn: () => commonService.getControl(screenCode),
    enabled: !!screenCode,
    staleTime: 5 * 60 * 1000, // 5 minutes
    gcTime: 10 * 60 * 1000, // 10 minutes
  })
}

export default useFetchControl
