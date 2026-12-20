using System;
using System.IO;
using System.IO.Compression;

namespace RDP_Portal
{
    /// <summary>
    /// 便携备份：把数据库、.rdp 文件与日志打成一个 zip，恢复时原样解回程序目录。
    /// 数据库连接是按操作创建的，备份时不存在长期占用的文件句柄。
    /// </summary>
    public static class AppBackup
    {
        public static string BackupDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "backups");

        public static string CreateBackup()
        {
            Directory.CreateDirectory(BackupDirectory);

            var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            var zipPath = Path.Combine(BackupDirectory, $"rdp-portal-backup-{stamp}.zip");

            using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);

            AddIfExists(zip, DatabaseContext.DatabasePath, "rdp-portal.db");

            if (Directory.Exists(Config.rdpDir))
            {
                foreach (var file in Directory.GetFiles(Config.rdpDir, "*.rdp"))
                {
                    AddIfExists(zip, file, "rdp-files/" + Path.GetFileName(file));
                }
            }

            AddIfExists(zip, Logger.GetLogPath(), "rdp-portal.log");

            Logger.Info($"Backup created: {zipPath}");
            return zipPath;
        }

        /// <summary>解包到程序目录；返回解出的文件数。</summary>
        public static int RestoreBackup(string zipPath)
        {
            var root = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
            var restored = 0;

            using var zip = ZipFile.OpenRead(zipPath);
            foreach (var entry in zip.Entries)
            {
                if (String.IsNullOrEmpty(entry.Name))
                {
                    continue; // 目录项
                }

                var target = Path.GetFullPath(Path.Combine(root, entry.FullName));
                if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("备份文件包含非法路径：" + entry.FullName);
                }

                var directory = Path.GetDirectoryName(target);
                if (!String.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                entry.ExtractToFile(target, true);
                restored++;
            }

            Logger.Info($"Backup restored from {zipPath}: {restored} file(s)");
            return restored;
        }

        private static void AddIfExists(ZipArchive zip, string path, string entryName)
        {
            if (!String.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                zip.CreateEntryFromFile(path, entryName, CompressionLevel.Optimal);
            }
        }
    }
}
