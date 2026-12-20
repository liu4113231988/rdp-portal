using System;
using System.Collections.Generic;
using System.Linq;

namespace RDP_Portal
{
    /// <summary>
    /// 树视图分组的纯逻辑：内部键与显示文案分离。
    /// 未分组节点用空字符串作为内部键、以「未分组」展示，因此用户真实创建一个
    /// 同名的「未分组」分组时，两者不会互相覆盖或合并。
    /// </summary>
    public static class GroupLayout
    {
        /// <summary>未分组节点的内部键。真实分组名不可能为空，故不会冲突。</summary>
        public const string UngroupedKey = "";

        /// <summary>未分组节点的显示文案，仅用于界面，不写回数据。</summary>
        public const string UngroupedDisplayName = "未分组";

        /// <summary>
        /// 取条目的分组内部键；分组名为空或分组已不存在时归入未分组。
        /// 返回的分组名与 realGroupNames 中的书写保持一致，便于作为节点键比较。
        /// </summary>
        public static string KeyOf(string? groupName, IEnumerable<string> realGroupNames)
        {
            if (string.IsNullOrWhiteSpace(groupName))
            {
                return UngroupedKey;
            }

            foreach (var name in realGroupNames)
            {
                if (string.Equals(name, groupName, StringComparison.OrdinalIgnoreCase))
                {
                    return name;
                }
            }

            return UngroupedKey;
        }

        /// <summary>
        /// 生成分组节点的内部键与显示文案：真实分组按显示名排序，未分组固定最后，
        /// 且仅当存在归属它的条目时才出现（避免空树里凭空多一个节点）。
        /// </summary>
        public static List<KeyValuePair<string, string>> BuildGroupNodes(
            IEnumerable<string> realGroupNames,
            IEnumerable<string?> profileGroupNames)
        {
            var names = new List<string>();

            foreach (var name in realGroupNames)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                if (!names.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
                {
                    names.Add(name);
                }
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);

            var nodes = names
                .Select(n => new KeyValuePair<string, string>(n, n))
                .ToList();

            if (profileGroupNames.Any(g => KeyOf(g, names) == UngroupedKey))
            {
                nodes.Add(new KeyValuePair<string, string>(UngroupedKey, UngroupedDisplayName));
            }

            return nodes;
        }
    }
}
