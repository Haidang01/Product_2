using System.Collections.Generic;

namespace Libs.Models.StockTransfer
{
    public class StockTransferSaveModel
    {
        public string User { get; set; }
        public List<StockTransferUpsertModel> ListDataChange { get; set; } = new List<StockTransferUpsertModel>();
    }
}
