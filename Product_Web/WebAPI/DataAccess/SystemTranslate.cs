using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemTranslate
    {
        public Guid Id { get; set; }
        public string TranslateCode { get; set; }
        public string Language1 { get; set; }
        public string Language2 { get; set; }
        public string Language3 { get; set; }
        public string Language4 { get; set; }
        public string Note { get; set; }
    }
}
