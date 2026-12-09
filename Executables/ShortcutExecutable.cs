using System.Diagnostics;
using System.IO;
using Shofi.Links;

namespace Shofi
{
    public class ShortcutExecutable : Executable
    {
        private readonly string _targetPath;

        public ShortcutExecutable(Lnk lnk)
            : base(lnk.DisplayName)
        {
            if (string.IsNullOrEmpty(lnk.TargetPath) || !File.Exists(lnk.TargetPath))
                throw new ArgumentException("Lnk has no TargetPath");
            _targetPath = lnk.TargetPath;
            Arguments = lnk.Arguments;
            if (!string.IsNullOrWhiteSpace(lnk.WorkingDirectory))
            {
                string work = Environment.ExpandEnvironmentVariables(lnk.WorkingDirectory.Trim());
                if (!string.IsNullOrWhiteSpace(work))
                    WorkingDirectory = work;
            }
        }

        public override ProcessStartInfo CreateStartInfo()
        {
            return new ProcessStartInfo(_targetPath)
            {
                UseShellExecute = false
            };
        }
    }
}
