namespace Shofi
{
    partial class ShofiWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShofiWindow));
            panel1 = new Panel();
            labelCountEl = new Label();
            textBoxCommand = new TextBox();
            panel2 = new Panel();
            listFiles = new ListBox();
            notifyIcon = new NotifyIcon(components);
            notifyContextMenuStrip = new ContextMenuStrip(components);
            openToolStripMenuItem = new ToolStripMenuItem();
            autorunToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            rescanToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            notifyContextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelCountEl);
            panel1.Controls.Add(textBoxCommand);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(741, 41);
            panel1.TabIndex = 0;
            // 
            // labelCountEl
            // 
            labelCountEl.AutoSize = true;
            labelCountEl.Location = new Point(690, 15);
            labelCountEl.Name = "labelCountEl";
            labelCountEl.Size = new Size(48, 15);
            labelCountEl.TabIndex = 1;
            labelCountEl.Text = "000/000";
            // 
            // textBoxCommand
            // 
            textBoxCommand.Location = new Point(3, 12);
            textBoxCommand.Name = "textBoxCommand";
            textBoxCommand.Size = new Size(681, 23);
            textBoxCommand.TabIndex = 0;
            textBoxCommand.TextChanged += textBoxCommand_TextChanged;
            textBoxCommand.KeyDown += textBoxCommand_KeyDown;
            // 
            // panel2
            // 
            panel2.Controls.Add(listFiles);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 41);
            panel2.Name = "panel2";
            panel2.Size = new Size(741, 129);
            panel2.TabIndex = 1;
            // 
            // listFiles
            // 
            listFiles.ItemHeight = 15;
            listFiles.Location = new Point(3, 2);
            listFiles.Name = "listFiles";
            listFiles.Size = new Size(735, 124);
            listFiles.TabIndex = 0;
            listFiles.KeyDown += listFiles_KeyDown;
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = notifyContextMenuStrip;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "Shofi";
            notifyIcon.Visible = true;
            // 
            // notifyContextMenuStrip
            // 
            notifyContextMenuStrip.Items.AddRange(new ToolStripItem[] { openToolStripMenuItem, autorunToolStripMenuItem, rescanToolStripMenuItem, exitToolStripMenuItem });
            notifyContextMenuStrip.Name = "notifyContextMenuStrip";
            notifyContextMenuStrip.Size = new Size(219, 114);
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(218, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // autorunToolStripMenuItem
            // 
            autorunToolStripMenuItem.Name = "autorunToolStripMenuItem";
            autorunToolStripMenuItem.Size = new Size(218, 22);
            autorunToolStripMenuItem.Text = "Launch at Windows startup";
            autorunToolStripMenuItem.Click += autorunToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(218, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // rescanToolStripMenuItem
            // 
            rescanToolStripMenuItem.Name = "rescanToolStripMenuItem";
            rescanToolStripMenuItem.Size = new Size(218, 22);
            rescanToolStripMenuItem.Text = "Rescan";
            rescanToolStripMenuItem.Click += rescanToolStripMenuItem_Click;
            // 
            // ShofiWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 170);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ShofiWindow";
            Text = "Shofi";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            notifyContextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox textBoxCommand;
        private ListBox listFiles;
        private Label labelCountEl;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip notifyContextMenuStrip;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem autorunToolStripMenuItem;
        private ToolStripMenuItem rescanToolStripMenuItem;
    }
}