using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SystemControl
{
    public class SystemOperationSearchAreaDto
    {
        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string ControlCode { get; set; }
        public string ControlName { get; set; }
        public string ControlAction { get; set; }
        public string ControlColor { get; set; }
        public string ControlIcon { get; set; }
        public string ControlParent { get; set; }
        public List<SystemOperationSearchAreaDto> listControlChild {  get; set; } = new List<SystemOperationSearchAreaDto>();
    }
}
