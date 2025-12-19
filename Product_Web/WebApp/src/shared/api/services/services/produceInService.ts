import axiosInstance from '@/config/axios';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const produceInService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/produceIn/search`, data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching list:', error);
      throw error;
    }
  },

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/produceIn/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/produceIn/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  // async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
  //   try {
  //     console.log(formData);
  //     const response: ApiResponse<number> = await axiosInstance.put(`/produceIn`, formData);
  //     return response;
  //   } catch (error) {
  //     console.error('Error', error);
  //     throw error;
  //   }
  // },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/produceIn`, formData);
      //const response: ApiResponse<number> = await axiosInstance.put(`http://118.70.132.5:3002/api/ServerPublic`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/produceIn/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },
  async exportData(data: Record<string, unknown>): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/produceIn/export-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/produceIn/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getStatus(data: string): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(
        `/produceIn/status-list?type=${data}`,
      );
      return response.data;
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

  async getPrintData(produceDate: string) {
    try {
      const response: ApiResponse<any> = await axiosInstance.get(
        `/produceIn/GetDataPrintPallet?produceDate=${produceDate}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async printLabel(data: any) {
    try {
      const response: ApiResponse<any> = await axiosInstance.post(`/produceIn/PrintLabel`, data);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default produceInService;
