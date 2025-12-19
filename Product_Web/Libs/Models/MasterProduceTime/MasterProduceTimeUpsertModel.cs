namespace Libs.Models.MasterProduceTime
{
    public class MasterProduceTimeUpsertModel
    {
        public int Id { get; set; }

        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public decimal SetupHour { get; set; }

        public decimal StandardProduceTimeHour { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }
    }
}
