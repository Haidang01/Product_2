import axiosInstance from '@/config/axios';
import { ApiResponse } from '@/@types/api';

export type ControlViewType = {
  listControl: Record<string, unknown>[];
  listColumnView: Record<string, unknown>[];
  listColumnInsert: Record<string, unknown>[];
  listColumnUpdate: Record<string, unknown>[];
  listColumnMiniTable: Record<string, unknown>[];
};
const systemControlService = {
  async getControl(screenCode: string): Promise<ControlViewType> {
    try {
      const response: ApiResponse<ControlViewType> = await axiosInstance.get(
        `/systemControl/getControl?screenCode=${screenCode}`,
      );
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default systemControlService;
