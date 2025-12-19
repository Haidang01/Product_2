using System;

namespace Libs.Models.MasterMold
{
    public class MasterMoldUpsertModel
    {
        public int Id { get; set; }

        public string MoldCode { get; set; }

        public string MoldName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }
    }
}
