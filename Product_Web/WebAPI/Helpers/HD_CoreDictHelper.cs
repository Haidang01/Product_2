using System.Collections.Generic;
using System.Globalization;

namespace WebAPI.Helpers
{
    public static class HD_CoreDictHelper
    {
        public static bool TryGetValue<T>(this IDictionary<string, object> dict, string key, out T value)
        {
            if (dict != null && dict.TryGetValue(key, out var obj) && obj is T castValue)
            {
                value = castValue;
                return true;
            }

            value = default!;

            if (typeof(T) == typeof(string))
            {
                value = (T)(object)string.Empty;
            }
            if (typeof(T) == typeof(int) || typeof(T) == typeof(double) || typeof(T) == typeof(decimal))
            {
                value = (T)(object)0;
            }

            return false;
        }

    }
}
