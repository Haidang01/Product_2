using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterProductProcess
{
    public class MasterProductProcessViewModel
    {
        public int Id { get; set; }

        public int? NumberProcess { get; set; }

        public string StageCode { get; set; }

        public List<ComboboxModel> StagesCode { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> ProductCombobox { get; set; }
        public List<ComboboxModel> ProcessCombobox { get; set; }

        public List<ComboboxModel> MachineCombobox { get; set; }

        public List<ComboboxModel> MaterialCombobox { get; set; }

        public List<ComboboxModel> WorkCenterCombobox { get; set; }
        public List<ComboboxModel> NumberProcessCombobox { get; set; }

        public List<StageDetailTableViewRes> TableView { get; set; } = new List<StageDetailTableViewRes>();
    }
    public class StageDetailTableViewRes
    {
        public int Id { get; set; }

        public string Machine { get; set; }

        public string Material { get; set; }

        public string WorkCenter { get; set; }
    }
}
