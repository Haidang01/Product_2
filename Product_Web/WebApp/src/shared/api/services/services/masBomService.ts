import axiosInstance from '@/config/axios';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { ApiResponse } from '@/@types/api';

const bomService = {
  async fetchBomList(data: FilterCriteria): Promise<Record<string, unknown>[]> {
    const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.post('/masterBom/search', data);
    return response.data;
  },

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/masterBom/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getUpdateDetail(id: string) {
    try {
      const response = await axiosInstance.get(`/masterBom/update-detail?parentCode=${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getClassificationByProductCode(productCode: string): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get(
        `/masterBom/get-classification?productCode=${productCode}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/masterBom`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterBom/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },
  async deleteById(productParentCode: string, startDate: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(
        `masterBom/RemoveVersionBom?productParentCode=${productParentCode}&startDate=${startDate}`,
      );
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/masterBom/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },
};
export default bomService;
