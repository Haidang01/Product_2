using Libs.Constants;
using Libs.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Libs.Helpers
{
    public static class Helpers
    {
        public static string GetDataName(this Dictionary<string, string> datas, string key)
        {
            var result = string.Empty;
            if (!string.IsNullOrEmpty(key))
            {
                result = datas.ContainsKey(key) ? datas[key] : null;
            }

            return result;
        }
        public static string JoinString(string? code, string? name)
        {
            string result = code ?? string.Empty;

            if (!string.IsNullOrEmpty(name))
            {
                result += $" ({name})";
            }

            return result;
        }
        public static string FormatDate(this DateTime date, DateFormat dateFormat)
        {
            string format = dateFormat.GetDescription();
            return date.ToString(format);
        }
        public static string FormatDecimal(this decimal value, CultureInfo culture = null)
        {
            culture ??= CultureInfo.InvariantCulture;

            // Format có phân cách hàng nghìn + tối đa 28 số thập phân
            //string str = value.ToString("#,0.#############################", culture);
            string str = value.ToString("#,0.###", culture);

            // Bỏ số 0 cuối nếu có
            if (str.Contains(culture.NumberFormat.NumberDecimalSeparator))
            {
                str = str.TrimEnd('0');
                str = str.TrimEnd(culture.NumberFormat.NumberDecimalSeparator.ToCharArray());
            }

            return str;
        }
    }
}
