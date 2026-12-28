using System;
using System.IO;

namespace StudentScoreSystem.utill
{
    /// <summary>
    /// 写文件前的备份 / 出错后的回滚工具。
    /// 文件路径统一取自 FinalConfig 里的 *BakPath。
    /// </summary>
    internal static class FileBackup
    {
        /// <summary>
        /// 把源文件复制到备份路径。源文件不存在时返回 false（没有可备份的内容）。
        /// </summary>
        public static bool Backup(string sourcePath, string bakPath)
        {
            if (!File.Exists(sourcePath))
            {
                return false;
            }

            // 目标已存在且带只读属性时，File.Copy 会直接抛"拒绝访问"
            ClearReadOnly(bakPath);

            // File.Copy 会连源文件的属性一起复制过来，
            // 源文件若刚好是只读的，备份也会变只读，下次覆盖就又失败 —— 所以复制完立即把属性刷回普通
            File.Copy(sourcePath, bakPath, true);
            File.SetAttributes(bakPath, FileAttributes.Normal);

            return true;
        }

        /// <summary>
        /// 用备份覆盖回目标文件。备份不存在时什么也不做。
        /// </summary>
        public static void Restore(string bakPath, string targetPath)
        {
            if (!File.Exists(bakPath))
            {
                return;
            }

            ClearReadOnly(targetPath);
            File.Copy(bakPath, targetPath, true);
        }

        /// <summary>
        /// 去掉文件的只读属性（文件不存在时忽略）。
        /// </summary>
        private static void ClearReadOnly(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            FileAttributes attrs = File.GetAttributes(path);
            if ((attrs & FileAttributes.ReadOnly) != 0)
            {
                File.SetAttributes(path, attrs & ~FileAttributes.ReadOnly);
            }
        }
    }
}
