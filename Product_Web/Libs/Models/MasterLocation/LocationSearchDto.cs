using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterLocation
{
    public class LocationSearchDto
    {
        public int Id { get; set; }

        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string Area { get; set; }
        public string Shelf { get; set; }
        public string Floor { get; set; }
        public string Cell { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
