import axiosInstance from '@/config/axios';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';

const productProcessService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/masterProductProcess/search`, data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching list:', error);
      throw error;
    }
  },

  async getDetail(mode: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(
        `/masterProductProcess?mode=${mode}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getEditDetail(
    productCode: string,
    processCode: string,
    numberProcess: string,
  ): Promise<Record<string, unknown>[]> {
    try {
      const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(
        `/masterProductProcess/getDataEdit?productCode=${productCode}&processCode=${processCode}&numberProcess=${numberProcess}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getDataDownload(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(
        `/masterProductProcess/get-data-download/?mode=${id}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async downloadTemplate(params: Record<string, unknown>): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterProductProcess/download-template', {
        params,
      });
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/masterProductProcess`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/masterProductProcess/UploadData', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/masterProductProcess/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default productProcessService;
