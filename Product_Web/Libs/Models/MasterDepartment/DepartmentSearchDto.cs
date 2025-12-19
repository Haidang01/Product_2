using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterDepartment
{
    public class DepartmentSearchDto
    {
        public int Id { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string FactoryCode { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
        public string UpdateDescription { get; set; }
    }
}
