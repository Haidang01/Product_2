using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterFactory
{
    public class MasterFactoryUpsertModel
    {
        public int Id { get; set; }
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public DateTime? AddDateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? ModDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVesionNo { get; set; }
    }
}
