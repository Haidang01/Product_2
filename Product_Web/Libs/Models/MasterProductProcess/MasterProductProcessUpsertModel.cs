using System.Collections.Generic;

namespace Libs.Models.MasterProductProcess
{
    public class MasterProductProcessUpsertModel
    {
     
        public List<int> ListDeletedId { get; set; } = new();

        public List<ProductProcessItemsDto> ProductProcessItemsDto { get; set; }
    }

    public class ProductProcessItemsDto
    {
        public int? NumberProcess { get; set; }

        public string ProcessCode { get; set; }

        public string ProductCode { get; set; }
        public string MachineCode { get; set; }
        public string MaterialCode { get; set; }
        public string WorkCenterCode { get; set; }
        public int? ProductProcessesId { get; set; }
        public int? ProductProcessDetailId { get; set; }
        
    }
}
