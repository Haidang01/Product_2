using Libs.Models.OperationAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SystemControl
{
    public class SystemControlSearchDto
    {
        public int Id { get; set; }
        public string ScreenCode { get; set; }
        public string ControlCode { get; set; }
        public string ControlName { get; set; }
        public string ControlLanguage { get; set; }
        public string ControlType { get; set; }
        public string ControlAction { get; set; }
        public string ControlHref { get; set; }
        public string ControlIcon { get; set; }
        public bool? ControlAllowNull { get; set; }
        public bool? ControlReadOnly { get; set; }
        public bool? ControlModelTarget { get; set; }
    }

    public class ControlColumnDto
    {
        public List<OperationActionSearchDto> TableConfig { get; set; } = new();
        public List<OperationActionUpsertDto> FormInsertConfig { get; set; } = new();
        public List<OperationActionUpsertDto> FormUpdateConfig { get; set; } = new();
        public List<OperationActionUpsertDto> listColumnMiniTable { get; set; } = new();
        public List<SystemOperationSearchAreaDto> SearchConfig { get; set; } = new();
        public List<OperationActionScreenDto> ScreenConfig { get; set; } = new();
    }
}