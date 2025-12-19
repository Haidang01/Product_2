import { FilterCriteria } from '@/@types';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import axiosInstance from '@/config/axios';

const produceInstructionProgressService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/produceInstructionProgress/search`, data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching mold list:', error);
      throw error;
    }
  },
  async getDetail(id: string) {
    try {
      const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(
        `/produceInstructionProgress/produce-in/${id}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getDetailProduceIn(id: string) {
    try {
      const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(
        `/produceInstructionProgress/produce-in-detail/${id}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default produceInstructionProgressService;
