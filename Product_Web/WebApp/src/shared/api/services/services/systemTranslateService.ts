import { ApiResponse, FilterCriteria } from "@/@types";
import { PaginatedResult } from "@/components/ui/HDSViewTablePaginated";
import axiosInstance from "@/config/axios";
import { FieldValues } from "react-hook-form";

const translateService = {
    async search(data: FilterCriteria, pageIndex: number, pageSize: number): Promise<PaginatedResult> {
        try {
            const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
                `/systemTranslate/search`,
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
            const response: ApiResponse<Record<string, unknown>> = await axiosInstance.get(`/systemTranslate/${id}`);
            return response.data;
        } catch (error) {
            console.error('Error', error);
            throw error;
        }
    },
    async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
        try {
            const response: ApiResponse<number> = await axiosInstance.put(`/systemTranslate`, formData);
            return response;
        } catch (error) {
            console.error('Error', error);
            throw error;
        }
    },

    async deleteById(id: string): Promise<ApiResponse<void>> {
        try {
            const response: ApiResponse<void> = await axiosInstance.delete(`/systemTranslate/${id}`);
            return response;
        } catch (error) {
            console.error('Error', error);
            throw error;
        }
    },

    async downloadTemplate(): Promise<string> {
        try {
            const response: ApiResponse<string> = await axiosInstance.get('/systemTranslate/download-template');
            return response.data;
        } catch (error) {
            console.error('Error downloading template:', error);
            throw error;
        }
    },

    async uploadFile(data: string): Promise<ApiResponse<boolean>> {
        try {
            const response: ApiResponse<boolean> = await axiosInstance.post('/systemTranslate/upload-data', data);
            return response;
        } catch (error) {
            console.error('Error uploading file:', error);
            throw error;
        }
    },
};
export default translateService;