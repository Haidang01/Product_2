import axiosInstance from '@/config/axios';
import { AutocompleteOption, FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api'

const produceWithdrawalDetailService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/produceWithdrawalDetail/search`,
        data,
        {
          params: { pageIndex, pageSize },
        }
      );
      return response.data;
    } catch (error) {
      console.error('Error fetching  list:', error);
      throw error;
    }
  },

  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/produceWithdrawalDetail/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/produceWithdrawalDetail`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async getEditDetail(productCode: string, wo: string): Promise<Record<string, unknown>[]> {
    try {
      const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(
        `/produceWithdrawalDetail/getBom?productCode=${productCode}&wo=${wo}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },

  async getProductOptionsByWo(wo: string): Promise<AutocompleteOption[]> {
    try {
      const response: ApiResponse<AutocompleteOption[]> = await axiosInstance.get(
        `/produceWithdrawalDetail/product-options-by-wo?wo=${wo}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  }
};

export default produceWithdrawalDetailService;
