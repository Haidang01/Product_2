using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterLocation
{
    public class MasterLocationUpsertModel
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
        public DateTime? AddDateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? ModDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVesionNo { get; set; }
    }
}
