using System;
using System.Collections.Generic;

namespace RazorKit.DataTables.Builders
{
    internal static class ColumnControlOptions
    {
        internal static string[] Actions(string[] actions)
        {
            if (actions == null) throw new ArgumentNullException(nameof(actions));
            if (Array.Exists(actions, string.IsNullOrWhiteSpace))
                throw new ArgumentException("Action names cannot be blank.", nameof(actions));
            return (string[])actions.Clone();
        }

        internal static object Row(int target, string[] content, string[] dropdown)
        {
            if (target < 0) throw new ArgumentOutOfRangeException(nameof(target));
            var items = new List<object>(Actions(content));
            var menu = Actions(dropdown);
            if (menu.Length > 0) items.Add(menu);
            return new { target, content = items };
        }
    }
}
