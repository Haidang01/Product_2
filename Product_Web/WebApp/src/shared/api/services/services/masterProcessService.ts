import axiosInstance from '@/config/axios';
import { ApiResponse, FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';

const processService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/masterProcess/search`,
        data,
        {
          params: { pageIndex, pageSize },
        }
      );
      return response.data;
    } catch (error) {
      console.error('Error fetching  data:', error);
      throw error;
    }
  },

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`masterProcess/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterProcess/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/masterProcess`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/masterProcess/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`masterProcess/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default processService;
