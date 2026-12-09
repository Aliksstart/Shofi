using System.Diagnostics;

namespace Shofi
{
    public abstract class Executable
    {
        public string Name { get; }

        // Command-line arguments taken from the shortcut's launch parameters.
        public string? Arguments { get; protected set; }

        // null means the process inherits the current directory.
        public string? WorkingDirectory { get; protected set; }

        protected Executable(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required", nameof(name));
            Name = name;
        }

        public abstract ProcessStartInfo CreateStartInfo();

        public void Run()
        {
            ProcessStartInfo startInfo = CreateStartInfo();
            if (!string.IsNullOrEmpty(Arguments))
                startInfo.Arguments = Arguments;
            if (!string.IsNullOrEmpty(WorkingDirectory))
                startInfo.WorkingDirectory = WorkingDirectory;
            Process.Start(startInfo);
        }
    }
}
