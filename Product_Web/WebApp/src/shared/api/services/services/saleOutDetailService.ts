import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';

const saleOutDetailService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post('/saleOutDetail/search', data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching mold list:', error);
      throw error;
    }
  },

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/saleOutDetail/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/saleOutDetail`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default saleOutDetailService;
