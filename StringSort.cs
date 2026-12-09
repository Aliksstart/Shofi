using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shofi
{
    
    class StringSort
    {
        public static string[] Sort(List<string> source, string value, out int ret_count_occurrences)
        {
            string lower = value.ToLower();
            List<string> startsWith = new List<string>();
            List<string> contains = new List<string>();

            foreach (string s in source)
            {
                string sl = s.ToLower();
                if (sl.StartsWith(lower))
                    startsWith.Add(s);
                else if (sl.Contains(lower))
                    contains.Add(s);
            }

            List<string> result = new List<string>(startsWith.Count + contains.Count);
            result.AddRange(startsWith);
            result.AddRange(contains);
            ret_count_occurrences = result.Count;
            return result.ToArray();
        }
    }
}
