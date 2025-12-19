using System.Collections.Generic;
using System.Dynamic;

namespace Libs.Models.PurchaseIn
{
    public class PurchaseInSaveModel
    {
        public string User { get; set; }
        public List<PurchaseInUpsertModel> ListDataInput { get; set; } = new List<PurchaseInUpsertModel>();
        //public List<ExpandoObject> ListDataInput { get; set; } = new List<ExpandoObject>();
    }
}
