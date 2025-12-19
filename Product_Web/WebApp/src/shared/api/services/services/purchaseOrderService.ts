import axiosInstance from '@/config/axios';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const purchaseOrderService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/purchaseOrder/search`, data, {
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
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/purchaseOrder/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getPrice(formData: FieldValues): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.post(
        `/purchaseOrder/unit-price`,
        formData,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getBranchCode(so: string): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(
        `/purchaseOrder/list-branch?sono=${so}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getPO(): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(`/purchaseOrder/list-po`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/purchaseOrder/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/purchaseOrder`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/purchaseOrder/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },
  async exportData(data: Record<string, unknown>[]): Promise<ApiResponse<string>> {
    try {
      const response: ApiResponse<string> = await axiosInstance.post('/purchaseOrder/export-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`/purchaseOrder/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async downloadPrint(poNo: string): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get(`/purchaseOrder/print?poNo=${poNo}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async listProductMaterial(soNo: string, brandCode: string): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(
        `/purchaseOrder/list-product-material-combobox?soNo=${soNo}&brandCode=${brandCode}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getPrintData(orderDate: string, poNo: string): Promise<{ dataTable: Record<string, unknown>[] }> {
    try {
      const response: ApiResponse<any> = await axiosInstance.get(
        `/purchaseOrder/GetDataPrintPallet?orderDate=${orderDate}&poNo=${poNo}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getListPoNo(orderDate: string) {
    try {
      const response: ApiResponse<any> = await axiosInstance.get(
        `/purchaseOrder/get-list-po-by-order-date?orderDate=${orderDate}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async printLabel(data: any) {
    try {
      const response: ApiResponse<any> = await axiosInstance.post(`/purchaseOrder/PrintLabel`, data);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default purchaseOrderService;
