using System.IO;

namespace Shofi
{
    public class Executables
    {
        private Dictionary<string, Executable> _executables;
        public event Action<Executable>? Added;
        public Executables()
        {
            _executables = new Dictionary<string, Executable>(StringComparer.OrdinalIgnoreCase); // key = DisplayName
        }
        private void loadFromFile() { }
        private void saveToFile() { }
        public async Task searchExe(string path, bool is_reverse) {
            if (!is_reverse)
            {
                await searchExe(path);
            }
            else
            { }
        }
        public async Task searchExe(string path) {
            DirectoryInfo directory = new DirectoryInfo(path);
            FileInfo[] files = await Task.Run(() => directory.GetFiles("*.exe"));
            foreach (FileInfo file in files)
            {
                add(new ExeExecutable(file));
            }
        }
        public void searchLnk(string path) {
            DirectoryInfo directory;
            FileInfo[] files;
            DirectoryInfo[] directories;
            try
            {
                directory = new DirectoryInfo(path);
                files = directory.GetFiles();
                directories = directory.GetDirectories();
            }
            catch (UnauthorizedAccessException) { return; }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            foreach (FileInfo fileLink in files)
            {
                if (fileLink.Extension == ".lnk")
                {
                    try
                    {
                        Links.Lnk lnk = new Links.Lnk(fileLink.FullName);
                        add(new ShortcutExecutable(lnk));
                    }
                    catch (FileFormatException) { }
                    catch (ArgumentException) { }
                }
            }

            foreach (DirectoryInfo di in directories)
            {
                searchLnk(di.FullName);
            }
        }
        private void add(Executable executable) {
            if (_executables.TryGetValue(executable.Name, out Executable? existing))
            {
                if (existing is ExeExecutable && executable is ShortcutExecutable)
                    _executables[executable.Name] = executable;
                return;
            }
            _executables.Add(executable.Name, executable);
            Added?.Invoke(executable);
        }
        public Executable? getExecutable(int index) {
            if (index >= _executables.Count)
                return null;
            return _executables.Values.ElementAt(index);
        }
        public Executable? getExecutable(string name) {
            _executables.TryGetValue(name, out Executable? executable);
            return executable;
        }
        public void Clear() {
            _executables.Clear();
        }
        public string[] GetNames() {
            return _executables.Values.Select(item => item.Name).ToArray();
        }
    }
}
