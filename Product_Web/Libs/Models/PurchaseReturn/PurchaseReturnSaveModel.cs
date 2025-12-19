using System.Collections.Generic;
using System.Dynamic;

namespace Libs.Models.PurchaseReturn
{
    public class PurchaseReturnSaveModel
    {
        public string User { get; set; }
        public List<PurchaseReturnUpsertModel> ListDataInput { get; set; } = new List<PurchaseReturnUpsertModel>();
        //public List<ExpandoObject> ListDataInput { get; set; } = new List<ExpandoObject>();
    }
}
