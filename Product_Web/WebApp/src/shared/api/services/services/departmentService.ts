import axiosInstance from '@/config/axios';
import {  FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const departmentService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/masterDepartment/search`, data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching mold list:', error);
      throw error;
    }
  },
  async deleteById(ids: string[]): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/masterDepartment`, { data: ids });
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(
        `/masterDepartment/detail?id=${id}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/masterDepartment`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterDepartment/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },
  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/masterDepartment/uploadData', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },
};

export default departmentService;
