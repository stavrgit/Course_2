using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Course_2.Tables
{
    public class Search
    {
        public static List<object> SearchEntities(IEnumerable<object> source, Type entityType, string query)
        {
            if (source == null) return new List<object>();
            var all = source.ToList();

            string q = query?.Trim().ToLowerInvariant() ?? string.Empty;
            if (string.IsNullOrEmpty(q))
                return all;

            var props = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var filtered = all.Where(entity =>
            {
                if (entity == null) return false;

                foreach (var prop in props)
                {
                    object val;
                    try
                    {
                        val = prop.GetValue(entity);
                    }
                    catch
                    {
                        continue;
                    }

                    if (val == null) continue;
                    string text = val.ToString();
                    if (string.IsNullOrEmpty(text)) continue;

                    if (text.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }

                return false;
            }).ToList();

            return filtered;
        }

    }
}
