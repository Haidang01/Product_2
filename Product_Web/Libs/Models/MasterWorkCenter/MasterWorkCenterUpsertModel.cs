namespace Libs.Models.MasterWorkCenter
{
    public class MasterWorkCenterUpsertModel
    {
        public int Id { get; set; }

        public string WorkCenterCode { get; set; }

        public string WorkCenterName { get; set; }

        public string ProductCode { get; set; }

        public string Group { get; set; }

        public string Type { get; set; }

        public string Class { get; set; }

        public string ProcessingFee { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }
    }
}
