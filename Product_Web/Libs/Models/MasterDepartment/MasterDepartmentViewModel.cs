using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterDepartment
{
    public class MasterDepartmentViewModel
    {
        public int Id { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string FactoryCode { get; set; }
        public object FactoryLs { get; set; }
        public DateTime? AddDateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? ModDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVesionNo { get; set; }
    }
}
