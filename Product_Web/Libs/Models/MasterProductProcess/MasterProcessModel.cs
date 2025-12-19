using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterProductProcess
{
    public class ProcessModel
    {
        public int NumberProcess { get; set; }
        public string ProductCode { get; set; }
        public string ProcessCode { get; set; }
        public string UpdateDescription { get; set; }
        public List<int> ListDeletedId { get; set; } = new();
        public List<DataTableItem> DataTable { get; set; }

        public class DataTableItem
        {
            public string MaterialCode { get; set; }
            public string WorkCenterCode { get; set; }
            public string MachineCode { get; set; }
        }
    }

}
