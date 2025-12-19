import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { ApiResponse } from '@/@types/api';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';

const labelPrintHistoryService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/labelPrintHistory/search`,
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

  //async getDetail(woNo: string, palletNo: string){
  //  try {
  //    const response: ApiResponse<Record<string, unknown>[]> = await axiosInstance.get(`/labelPrintHistory/GetDetail?woNo=${woNo}&palletNo=${palletNo}`);
  //    return response.data;
  //  } catch (error) {
  //    console.error('Error', error);
  //    throw error;
  //  }
  //},

};

export default labelPrintHistoryService;
