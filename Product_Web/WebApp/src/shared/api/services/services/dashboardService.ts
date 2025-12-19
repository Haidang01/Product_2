import axiosInstance from "@/config/axios";


const dashboardService = {
    getDashboardData: async (searchData?: Record<string, unknown>) => {
        try {
            const response = await axiosInstance.post('/dashboard/search', searchData);
            return response.data;
        } catch (error) {
            console.error('Error', error);
            throw error;
        }
    }

};
export default dashboardService; 