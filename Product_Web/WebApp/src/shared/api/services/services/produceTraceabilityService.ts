import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const traceabilityService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(`/produceTraceability/search`, data, {
        params: { pageIndex, pageSize },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching  list:', error);
      throw error;
    }
  },
  async getPurchaseDetail(branchCode: string, soNo: string, batchNo: string) {
    try {
      const response = await axiosInstance.get(`/produceTraceability/getPurchaseInDetail`, {
        params: { branchCode, soNo, batchNo },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching  list:', error);
      throw error;
    }
  },
  async getProduceInDetail(branchCode: string, soNo: string, batchNo: string) {
    try {
      const response = await axiosInstance.get(`/produceTraceability/getProduceInDetail`, {
        params: { branchCode, soNo, batchNo },
      });
      return response.data;
    } catch (error) {
      console.error('Error fetching  list:', error);
      throw error;
    }
  },
};

export default traceabilityService;
