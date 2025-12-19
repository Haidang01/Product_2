using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemDictionary
    {
        public Guid Id { get; set; }
        public string DictionaryCode { get; set; }
        public string Type { get; set; }
        public string DictionaryItemKey { get; set; }
        public string DictionaryItemValue { get; set; }
        public string Note { get; set; }
    }
}
