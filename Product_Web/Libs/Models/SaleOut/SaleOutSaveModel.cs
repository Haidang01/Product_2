using System.Collections.Generic;

namespace Libs.Models.SaleOut
{
    public class SaleOutSaveModel
    {
        public string User { get; set; }
        public List<SaleOutUpsertModel> ListDataOutput { get; set; } = new List<SaleOutUpsertModel>();
    }
}
