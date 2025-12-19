import axiosInstance from '@/config/axios';
import { FilterCriteria } from '@/@types';
import { FieldValues } from 'react-hook-form';
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated';
import { ApiResponse } from '@/@types/api';

const productService = {
  async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/masterItem/search`,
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
      const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/masterItem/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(`/masterItem`, formData);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(`masterItem/${id}`);
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
  async downloadTemplate(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterItem/download-template');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },
  async downloadTemplatePrintLabel(): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get('/masterItem/download-template-printlabel');
      return response.data;
    } catch (error) {
      console.error('Error downloading template:', error);
      throw error;
    }
  },
  initControl(): Promise<ApiResponse<Record<string, unknown>>> {
    return axiosInstance.get('/masterProduct/initControls');
  },

  exportData(groupCode: string) {
    return axiosInstance.get<ApiResponse<string>>('/masterProduct/ExportDataByGroupCode', {
      params: { groupCode },
    });
  },

  async uploadFile(data: string): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post('/masterItem/upload-data', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },
  // async uploadFilePrintLabel(data: string): Promise<ApiResponse<string>> {
  //   try {
  //     const response: ApiResponse<string> = await axiosInstance.post('/masterItem/upload-data-printlabel', data);
  //     return response;
  //   } catch (error) {
  //     console.error('Error uploading file:', error);
  //     throw error;
  //   }
  // },
  async uploadFilePrintLabel(data: string): Promise<ApiResponse<string>> {
    try {
      //const response: ApiResponse<string> = await axiosInstance.post('http://192.168.1.215:8100/api/ServerPublic/upload-data-printlabel', data);
      const response: ApiResponse<string> = await axiosInstance.post('http://118.70.132.5:3002/api/ServerPublic/upload-data-printlabel', data);
      return response;
    } catch (error) {
      console.error('Error uploading file:', error);
      throw error;
    }
  },

  uploadFileUpdate(body: string): Promise<ApiResponse<string>> {
    return axiosInstance.post('/masterProduct/uploadUpdateData', body);
  },

  uploadImg(files: { fileName: string; fileData: string }[]): Promise<ApiResponse<string>> {
    return axiosInstance.post('/masterProduct/uploadProductImage', files);
  },

  remove(id: string): Promise<ApiResponse<void>> {
    return axiosInstance.get(`/masterProduct/delete`, {
      params: { id },
    });
  },
};

export default productService;
