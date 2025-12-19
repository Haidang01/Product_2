using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.UserConfig
{
    public class UserConfigViewModelDto
    {
        public int Id { get; set; }
        public string ConfigKey { get; set; }
        public string Description { get; set; }
        public string ConfigValue { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }

    }
}
