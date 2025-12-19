namespace Libs.Models.ProduceWithdrawalDetail
{
    public class ProduceWithdrawalDetailUpsertModel
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string LotNo { get; set; }
        public string ProductName { get; set; }
        public string WithdrawalQuantityPlan { get; set; }
        public string WithdrawalQty { get; set; }
        public int LineId { get; set; }
        public string? UpdateDescription { get; set; }
    }
}
