import axiosInstance from '@/config/axios';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { FieldValues } from 'react-hook-form';

const saleOutService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/saleOut/search`, data, {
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
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/saleOut/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/saleOut/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/saleOut`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/saleOut/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/saleOut/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getLocation(warehouseCode: string): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(
        `/masterLocation/GetLocationCombobox?warehouseCode=${warehouseCode}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default saleOutService;
