import { FilterCriteria } from '@/@types';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import axiosInstance from '@/config/axios';
import { FieldValues } from 'react-hook-form';

const stockInventoryService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/stockInventory/search`, data, {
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
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/stockInventory/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/stockInventory`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/stockInventory/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async updateInventory(inventoryDate: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.get(
        `/stockInventory/UpdateInventory?inventoryDate=${inventoryDate}`,
      );
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default stockInventoryService;
