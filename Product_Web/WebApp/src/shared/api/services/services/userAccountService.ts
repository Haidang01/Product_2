import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { PermissionGroup } from '@/store';
import { ApiResponse } from '@/@types/api';

const systemAccountService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/userAccount/search`,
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

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/userAccount/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/systemAccount/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/systemAccount`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async changePassword(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/systemAccount/change-password`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/systemAccount/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/systemAccount/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getPermissions(username: string): Promise<PermissionGroup> {
    try {
      const response: ApiResponse<PermissionGroup> = await axiosInstance.get(`/systemLogin/permissions?username=${username}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async login(data: Record<string, unknown>): Promise<unknown> {
    try {
      const response: ApiResponse<unknown> = await axiosInstance.post('/systemLogin/signin', data);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  }
};

export default systemAccountService;
