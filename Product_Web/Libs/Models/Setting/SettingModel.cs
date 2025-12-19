using System.Collections.Generic;
using Libs.Models.Language;

namespace Libs.Models.Setting
{
    public class SettingModel
    {
        public List<LangControlModel> ListLangControl { get; set; }
        public List<LanguageModel> ListLanguage { get; set; }
    }
}
