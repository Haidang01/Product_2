import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const saleOrderService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/saleOrder/search`, data, {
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
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/saleOrder/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getProductCode(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(
        `/saleOrder/reloadProduct?productCode=${id}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getPrice(formData: FieldValues): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.post(
        `/saleOrder/unit-price`,
        formData,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/saleOrder/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/saleOrder`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async handleExportData(data: Record<string, unknown>[] | undefined): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.post('/saleOrder/export-data', data);
      return response.data;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/saleOrder/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async uploadFileEdit(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/saleOrder/upload-data-update', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/saleOrder/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default saleOrderService;
