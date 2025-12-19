using Libs.Models.ProduceInstruction;

namespace Libs.Models.Commons
{
    public class SearchReqModel
    {
        public string ItemCode { get; set; }

        public string ItemValue { get; set; }

        public string Negation { get; set; }

        public string Comparison { get; set; }


    }
}