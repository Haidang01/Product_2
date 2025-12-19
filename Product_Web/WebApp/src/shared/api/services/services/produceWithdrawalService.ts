import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api'

const produceWithdrawalService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/produceWithdrawal/search`,
        data,
        {
          params: { pageIndex, pageSize },
        }
      );
      return response.data;
    } catch (error) {
      console.error('Error fetching  list:', error);
      throw error;
    }
  },
};

export default produceWithdrawalService;
