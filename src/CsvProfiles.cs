using System;
using System.Collections.Generic;
using System.Linq;

namespace RDP_Portal
{
    /// <summary>CSV 中的一行条目，列与导出格式对称。</summary>
    public class CsvProfileRow
    {
        public string Name = "";
        public string Computer = "";
        public string Username = "";
        public string Domain = "";
        public string GroupName = "";
        public int DesktopWidth = 1280;
        public int DesktopHeight = 720;
        public int ScreenMode = 1;
        public int ColorDepth = 24;
        public int AudioMode = 0;
        public int RedirectPrinters = 1;
        public int RedirectClipboard = 1;
        public int RedirectDrives = 0;
        public int RedirectPorts = 0;
        public int RedirectSmartCards = 0;
        public int PromptForCredentials = 0;
    }

    /// <summary>把导出的 CSV 解析为条目行，并过滤缺字段与重名的行。</summary>
    public static class CsvProfiles
    {
        /// <summary>导出列顺序，无表头时按此顺序解析。</summary>
        public static readonly string[] Columns =
        {
            "Name", "Computer", "Username", "Domain", "GroupName", "DesktopWidth", "DesktopHeight",
            "ScreenMode", "ColorDepth", "AudioMode", "RedirectPrinters", "RedirectClipboard",
            "RedirectDrives", "RedirectPorts", "RedirectSmartCards", "PromptForCredentials"
        };

        /// <param name="existingNames">现有条目名，用于去重（大小写不敏感）。</param>
        /// <param name="skipped">被跳过的行数：缺 Name/Computer，或与现有/文件内已有名称重复。</param>
        public static List<CsvProfileRow> Parse(string text, IEnumerable<string> existingNames, out int skipped)
        {
            skipped = 0;
            var result = new List<CsvProfileRow>();
            var rows = Csv.Parse(text);
            if (rows.Count == 0)
            {
                return result;
            }

            var header = rows[0];
            var hasHeader = header.Any(c => string.Equals(c.Trim(), "Name", StringComparison.OrdinalIgnoreCase))
                && header.Any(c => string.Equals(c.Trim(), "Computer", StringComparison.OrdinalIgnoreCase));

            var seen = new HashSet<string>(
                (existingNames ?? Enumerable.Empty<string>())
                    .Select(n => (n ?? "").Trim())
                    .Where(n => n.Length > 0),
                StringComparer.OrdinalIgnoreCase);

            int IndexOf(string column)
            {
                if (!hasHeader)
                {
                    return Array.IndexOf(Columns, column);
                }

                for (var i = 0; i < header.Count; i++)
                {
                    if (string.Equals(header[i].Trim(), column, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }

                return -1;
            }

            string Field(List<string> row, string column)
            {
                var index = IndexOf(column);
                return index >= 0 && index < row.Count ? row[index].Trim() : "";
            }

            int FieldInt(List<string> row, string column, int fallback)
            {
                var raw = Field(row, column);
                return Int32.TryParse(raw, out var value) ? value : fallback;
            }

            for (var i = hasHeader ? 1 : 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var name = Field(row, "Name");
                var computer = Field(row, "Computer");

                if (name.Length == 0 || computer.Length == 0)
                {
                    skipped++;
                    continue;
                }

                // 同名条目会共用同一个 .rdp 文件，导入时直接跳过
                if (!seen.Add(name))
                {
                    skipped++;
                    continue;
                }

                result.Add(new CsvProfileRow
                {
                    Name = name,
                    Computer = computer,
                    Username = Field(row, "Username"),
                    Domain = Field(row, "Domain"),
                    GroupName = Field(row, "GroupName"),
                    DesktopWidth = FieldInt(row, "DesktopWidth", 1280),
                    DesktopHeight = FieldInt(row, "DesktopHeight", 720),
                    ScreenMode = FieldInt(row, "ScreenMode", 1),
                    ColorDepth = FieldInt(row, "ColorDepth", 24),
                    AudioMode = FieldInt(row, "AudioMode", 0),
                    RedirectPrinters = FieldInt(row, "RedirectPrinters", 1),
                    RedirectClipboard = FieldInt(row, "RedirectClipboard", 1),
                    RedirectDrives = FieldInt(row, "RedirectDrives", 0),
                    RedirectPorts = FieldInt(row, "RedirectPorts", 0),
                    RedirectSmartCards = FieldInt(row, "RedirectSmartCards", 0),
                    PromptForCredentials = FieldInt(row, "PromptForCredentials", 0)
                });
            }

            return result;
        }
    }
}
