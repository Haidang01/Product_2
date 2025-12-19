import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';

const stockReportInventoryService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/stockReportInventory/search`,
        data,
        {
          params: { pageIndex, pageSize },
        }
      );
      return response.data;
    } catch (error) {
      console.error('Error fetching mold list:', error);
      throw error;
    }
  },

  async getDetail(id: string) {
    try {
      const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(`/stockReportInventory/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/stockReportInventory`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/stockReportInventory/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  
  async updateInventory(inventoryDate: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.get(
        `/stockReportInventory/UpdateInventory?inventoryDate=${inventoryDate}`,
      );
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default stockReportInventoryService;
