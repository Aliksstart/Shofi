using System.Diagnostics;
using System.IO;

namespace Shofi
{
    public class ExeExecutable : Executable
    {
        private readonly string _path;

        public ExeExecutable(FileInfo file)
            : base(Path.GetFileNameWithoutExtension(file.Name))
        {
            if (!file.Extension.Equals(".exe", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"File: {file.FullName} is not an executable");
            _path = file.FullName;
        }

        public override ProcessStartInfo CreateStartInfo()
        {
            return new ProcessStartInfo(_path)
            {
                UseShellExecute = false
            };
        }
    }
}
