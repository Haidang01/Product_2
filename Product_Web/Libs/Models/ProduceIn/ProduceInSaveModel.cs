using System.Collections.Generic;

namespace Libs.Models.ProduceIn
{
    public class ProduceInSaveModel
    {
        public string User { get; set; }
        public List<ProduceInUpsertModel> ListDataInput { get; set; } = new List<ProduceInUpsertModel>();
    }
}
