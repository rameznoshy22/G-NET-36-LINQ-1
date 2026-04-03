using System;
using System.Collections.Generic;
using System.Text;

namespace L1.Helpers
{
    public class StringCaseInsensitiveComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }
}
