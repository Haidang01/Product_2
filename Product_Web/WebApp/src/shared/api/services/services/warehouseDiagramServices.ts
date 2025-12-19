import axiosInstance from '@/config/axios';

const warehouseDiagramService = {
  async getDiagram(warehouseCode: string) {
    try {
      const response = await axiosInstance.get(`/warehouseDiagram/get-diagram`, {
        params: { warehouseCode },
      });
      return response;
    } catch (error) {
      console.error('Error fetching mold list:', error);
      throw error;
    }
  },

  async getSlotDetails(id: string, warehouse: string) {
    try {
      const response = await axiosInstance.get(`/warehouseDiagram/get-slot-details`, {
        params: { id, warehouse },
      });
      return response;
    } catch (error) {
      console.error('Error', error);
      throw error;
    }
  },
};

export default warehouseDiagramService;
