using Microsoft.Win32;

namespace Shofi
{
    public partial class ShofiWindow : Form
    {
        Executables _executables;
        private int _countElCurrent;
        private int _countElFull;

        private const int HotKeyId = 1;
        private const int WM_HOTKEY = 0x0312;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RuntimeHotKeyHelper.TryRegister(
                Handle, HotKeyId,
                HotKeyModifiers.Win | HotKeyModifiers.Alt | HotKeyModifiers.NoRepeat,
                Keys.C,
                out _);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            RuntimeHotKeyHelper.TryUnregister(Handle, HotKeyId, out _);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HotKeyId)
            {
                if (Visible)
                    HidenForm();
                else
                    ShowForm();
                return;
            }
            base.WndProc(ref m);
        }

        private void HidenForm()
        {
            Visible = false;
        }
        private void ShowForm()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }
        public ShofiWindow()
        {
            InitializeComponent();
            autorunToolStripMenuItem.CheckState = isShofiInStartupRun()
                ? CheckState.Checked
                : CheckState.Unchecked;
            _executables = new Executables();
            _executables.Added += _executables_Added;
            Load += ShofiWindow_Load;
            notifyIcon.Click += NotifyIcon_Click;
        }

        private void NotifyIcon_Click(object? sender, EventArgs e)
        {
            if (e.GetType() == typeof(MouseEventArgs))
            {
                if (((MouseEventArgs)e).Button == MouseButtons.Left) ShowForm();
            }
        }

        private async void ShofiWindow_Load(object? sender, EventArgs e)
        {
            await searchApplications();
            HidenForm();
        }

        private async Task searchApplications()
        {
            await _executables.searchExe("C:\\Windows\\");
            _executables.searchLnk(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
            _executables.searchLnk(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu));
            _executables.searchLnk(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu));
        }

        private async void rescan()
        {
            _executables.Clear();
            _countElCurrent = 0;
            _countElFull = 0;
            textBoxCommand.Clear();
            listFiles.Items.Clear();
            updateLabelCount();
            await searchApplications();
        }

        private void _executables_Added(Executable obj)
        {
            listFiles.Items.Add(obj.Name);
            _countElCurrent = listFiles.Items.Count;
            _countElFull = listFiles.Items.Count;
            updateLabelCount();
        }

        private void textBoxCommand_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    HidenForm();
                    break;
                case Keys.Enter:
                    string command = textBoxCommand.Text.ToLower();
                    if (command == "exit")
                    {
                        Close();
                        break;
                    }
                    if (command == "shofi_rescan")
                    {
                        rescan();
                        break;
                    }
                    string name_application = textBoxCommand.Text;
                    Executable? executable = _executables.getExecutable(name_application);
                    if (executable != null)
                    {
                        runApplication(executable);
                        HidenForm();
                        return;
                    }
                    if (File.Exists(name_application))
                    {
                        if (name_application.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                            runApplication(new ShortcutExecutable(new Links.Lnk(name_application)));
                        else
                            runApplication(new ExeExecutable(new FileInfo(name_application)));
                        HidenForm();
                        return;
                    }
                    MessageBox.Show("Application is not found", "Shofi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case Keys.Down:
                    listFiles.Focus();
                    listFiles.SelectedIndex = 0;
                    break;

            }
        }

        private void listFiles_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                HidenForm();
            if (e.KeyCode == Keys.Up)
            {
                if (listFiles.SelectedIndex == 0)
                {
                    listFiles.SelectionMode = SelectionMode.None;
                    listFiles.SelectionMode = SelectionMode.One;
                    textBoxCommand.Focus();
                }
            }
            if (e.KeyCode == Keys.Enter)
            {
                int selectedIndex = listFiles.SelectedIndex;
                Executable? app = _executables.getExecutable((string)listFiles.Items[selectedIndex]);
                if (app != null)
                {
                    runApplication(app);
                }
            }
        }
        private void runApplication(Executable executable)
        {
            executable.Run();
            HidenForm();
        }

        private void textBoxCommand_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCommand.Text.Length > 0)
            {
                List<string> lsl = new List<string>(_executables.GetNames());
                string[] sorts = StringSort.Sort(lsl, textBoxCommand.Text, out _countElCurrent);
                listFiles.Items.Clear();
                foreach (string s in sorts) { listFiles.Items.Add(s); }
            }
            else
            {
                listFiles.Items.Clear();
                foreach (string s in _executables.GetNames()) { listFiles.Items.Add(s); }
                _countElCurrent = _countElFull;
            }
            updateLabelCount();
        }
        private void updateLabelCount()
        {
            labelCountEl.Text = $"{_countElCurrent}/{_countElFull}";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm();
        }

        private static bool isShofiInStartupRun()
        {
            object? value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run",
                "Shofi",
                null);
            return value is string path && !string.IsNullOrWhiteSpace(path);
        }

        private void autorunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using RegistryKey? key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run");
            if (key == null)
                return;

            if (isShofiInStartupRun())
            {
                key.DeleteValue("Shofi", false);
                autorunToolStripMenuItem.CheckState = CheckState.Unchecked;
            }
            else
            {
                key.SetValue("Shofi", $"\"{Application.ExecutablePath}\"");
                autorunToolStripMenuItem.CheckState = CheckState.Checked;
            }
        }

        private void rescanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rescan();
        }
    }
}