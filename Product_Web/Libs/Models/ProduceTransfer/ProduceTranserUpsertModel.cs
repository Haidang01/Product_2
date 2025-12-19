using System;

namespace Libs.Models.ProduceTransfer
{
    public class ProduceTranserUpsertModel
    {
        public int Id { get; set; }
        public decimal Quantity { get; set; }
        public DateTime TransferDate { get; set; }
        public string WarehouseCode { get; set; }
        public string FromLocationCode { get; set; }
        public string DestinationCode { get; set; }
        public string ToLocationCode { get; set; }
        public string LotNo { get; set; }
        public int UpdVersionNo { get; set; }
        public string User { get; set; }
        public string UpdateDescription { get; set; }
    }
}
