using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemConstant
    {
        public Guid Id { get; set; }
        public string ConstantCode { get; set; }
        public string ConstantName { get; set; }
        public string ConstantValue { get; set; }
        public string SelectCommand { get; set; }
    }
}
