import { FilterCriteria } from '@/@types';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import axiosInstance from '@/config/axios';

const produceInstructionHistoryService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post('/produceInstruction/search-history', data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching list:', error);
      throw error;
    }
  },
};

export default produceInstructionHistoryService;
