namespace Titanium
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Drawing;
    using System.IO;
    using System.Windows.Forms;

    public class Titanium2 : Form
    {
        private PictureBox add;
        public bool bSaveState = false;
        private Button button1;
        private Button button2;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private IContainer components = null;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem;
        private FileSystemWatcher fsw = new FileSystemWatcher(".");
        private GroupBox groupBox1;
        private ListView listView1;
        private string m_path = Environment.CurrentDirectory;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem minimizeToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private PictureBox remove;
        private ToolStripMenuItem saveListAndCompressFilesToolStripMenuItem;
        private ToolStripMenuItem saveListToolStripMenuItem;
        private StatusStrip statusStrip1;
        private TextBox textBox1;
        private TextBox textBox2;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSeparator toolStripSeparator2;
        private ListView listView2;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Button button3;
        private Button button4;
        private GroupBox groupBox2;
        private ToolStripStatusLabel toolStripStatusLabel1;

        public Titanium2()
        {
            this.InitializeComponent();
            this.listView1.DoubleClick += new EventHandler(this.listView1_DoubleClick);
            this.listView2.DoubleClick += new EventHandler(this.listView2_DoubleClick);
            base.Show();
            Application.DoEvents();
            this.Populate();
            this.listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            this.listView1.ColumnWidthChanging += new ColumnWidthChangingEventHandler(this.listView1_ColumnWidthChanging);
            this.listView2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            this.listView2.ColumnWidthChanging += new ColumnWidthChangingEventHandler(this.listView2_ColumnWidthChanging);
            this.fsw.EnableRaisingEvents = true;
            this.fsw.Changed += new FileSystemEventHandler(this.Rebuild);
            this.fsw.Renamed += new RenamedEventHandler(this.Rebuild);
            this.fsw.Deleted += new FileSystemEventHandler(this.Rebuild);
            this.fsw.Created += new FileSystemEventHandler(this.Rebuild);
            this.fit();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void add_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listView1.SelectedItems.Count; i++)
            {
                ListViewItem a = this.listView1.SelectedItems[i];
                if ((a.SubItems[1].Text != "<DIRECTORY>") && (a.SubItems[1].Text != "<PARENT>"))
                {
                    this.Insert(a);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listView1.SelectedItems.Count; i++)
            {
                ListViewItem a = this.listView1.SelectedItems[i];
                if ((a.SubItems[1].Text != "<DIRECTORY>") && (a.SubItems[1].Text != "<PARENT>"))
                {
                    this.Insert(a);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in this.listView1.Items)
            {
                item.Selected = true;
            }
            for (int i = 0; i < this.listView1.SelectedItems.Count; i++)
            {
                ListViewItem a = this.listView1.SelectedItems[i];
                if ((a.SubItems[1].Text != "<DIRECTORY>") && (a.SubItems[1].Text != "<PARENT>"))
                {
                    this.Insert(a);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listView2.SelectedIndices.Count; i++)
            {
                this.listView2.Items.RemoveAt(this.listView2.SelectedIndices[i--]);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.listView2.Items.Clear();
        }

        private void dir(DirectoryInfo d)
        {
            ListViewItem item;
            this.listView1.Items.Add(item = new ListViewItem(d.Name));
            item.SubItems.Add("<DIRECTORY>");
            item.SubItems.Add(d.LastWriteTime.ToString());
            item.BackColor = Color.Green;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void file(FileInfo d)
        {
            ListViewItem item;
            this.listView1.Items.Add(item = new ListViewItem(d.Name));
            item.SubItems.Add(string.Format("{0:F2}", ((float)d.Length) / 1024f) + "KB");
            item.SubItems.Add(d.LastWriteTime.ToString());
        }

        private void fit()
        {
            for (int i = 0; i < 3; i++)
            {
                this.listView2.Columns[i].Width = this.listView1.Columns[i].Width;
            }
            this.listView2.Width = this.listView1.Width;
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Titanium2));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.saveListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveListAndCompressFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.minimizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.remove = new System.Windows.Forms.PictureBox();
            this.add = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.remove)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.add)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Trebuchet MS", 8.25F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(697, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.toolStripSeparator2,
            this.saveListToolStripMenuItem,
            this.saveListAndCompressFilesToolStripMenuItem,
            this.toolStripSeparator1,
            this.minimizeToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Trebuchet MS", 8.25F);
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.fileToolStripMenuItem.Text = "Options";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.newToolStripMenuItem.Text = "New List";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.openToolStripMenuItem.Text = "Open List";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(157, 6);
            // 
            // saveListToolStripMenuItem
            // 
            this.saveListToolStripMenuItem.Name = "saveListToolStripMenuItem";
            this.saveListToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.saveListToolStripMenuItem.Text = "Save List";
            this.saveListToolStripMenuItem.Click += new System.EventHandler(this.saveListToolStripMenuItem_Click);
            // 
            // saveListAndCompressFilesToolStripMenuItem
            // 
            this.saveListAndCompressFilesToolStripMenuItem.Name = "saveListAndCompressFilesToolStripMenuItem";
            this.saveListAndCompressFilesToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.saveListAndCompressFilesToolStripMenuItem.Text = "Save +  Compress";
            this.saveListAndCompressFilesToolStripMenuItem.Click += new System.EventHandler(this.saveListAndCompressFilesToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(157, 6);
            // 
            // minimizeToolStripMenuItem
            // 
            this.minimizeToolStripMenuItem.Name = "minimizeToolStripMenuItem";
            this.minimizeToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.minimizeToolStripMenuItem.Text = "Minimize";
            this.minimizeToolStripMenuItem.Click += new System.EventHandler(this.minimizeToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // listView1
            // 
            this.listView1.AutoArrange = false;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(6, 15);
            this.listView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(326, 268);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "File Name";
            this.columnHeader1.Width = 98;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Size";
            this.columnHeader2.Width = 90;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Date/Time";
            this.columnHeader3.Width = 113;
            // 
            // remove
            // 
            this.remove.BackColor = System.Drawing.Color.Transparent;
            this.remove.Location = new System.Drawing.Point(1006, 489);
            this.remove.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(55, 49);
            this.remove.TabIndex = 3;
            this.remove.TabStop = false;
            this.remove.Click += new System.EventHandler(this.remove_Click);
            // 
            // add
            // 
            this.add.BackColor = System.Drawing.Color.Transparent;
            this.add.Location = new System.Drawing.Point(929, 489);
            this.add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(55, 49);
            this.add.TabIndex = 3;
            this.add.TabStop = false;
            this.add.Click += new System.EventHandler(this.add_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(6, 288);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(160, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Add Selected";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(172, 288);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(160, 23);
            this.button2.TabIndex = 5;
            this.button2.Text = "Add All";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listView1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(12, 26);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(338, 319);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " File List";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 350);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(697, 22);
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.IsLink = true;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(682, 17);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Click += new System.EventHandler(this.toolStripStatusLabel1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(929, 490);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(189, 21);
            this.textBox1.TabIndex = 11;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(929, 517);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(189, 21);
            this.textBox2.TabIndex = 12;
            // 
            // listView2
            // 
            this.listView2.AutoArrange = false;
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(6, 15);
            this.listView2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(326, 268);
            this.listView2.TabIndex = 9;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "File Name";
            this.columnHeader4.Width = 98;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Size";
            this.columnHeader5.Width = 90;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Data / Time";
            this.columnHeader6.Width = 113;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(6, 288);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(160, 23);
            this.button3.TabIndex = 10;
            this.button3.Text = "Remove Selected";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(172, 288);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(160, 23);
            this.button4.TabIndex = 11;
            this.button4.Text = "Remove All";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.listView2);
            this.groupBox2.Location = new System.Drawing.Point(356, 26);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(338, 319);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = " Current Patch";
            // 
            // Titanium2
            // 
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(697, 372);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.add);
            this.Controls.Add(this.remove);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(713, 411);
            this.MinimumSize = new System.Drawing.Size(713, 411);
            this.Name = "Titanium2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Titanium";
            this.Load += new System.EventHandler(this.Titanium_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.remove)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.add)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private bool inlist(string a)
        {
            for (int i = 0; i < this.listView2.Items.Count; i++)
            {
                if (this.listView2.Items[i].Text == a)
                {
                    return true;
                }
            }
            return false;
        }

        private void Insert(ListViewItem a)
        {
            string str = this.path.Remove(0, Environment.CurrentDirectory.Length) + @"\" + a.Text;
            if (str.StartsWith(@"\"))
            {
                str = str.Substring(1);
            }
            if (!this.inlist(str))
            {
                ListViewItem item = a.Clone() as ListViewItem;
                item.Text = str;
                this.listView2.Items.Add(item);
            }
        }

        private void listView1_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (this.listView1.SelectedIndices.Count == 1)
            {
                int num = this.listView1.SelectedIndices[0];
                ListViewItem a = this.listView1.Items[num];
                if (a.SubItems[1].Text == "<DIRECTORY>")
                {
                    this.path = this.path + @"\" + a.Text;
                    this.Populate();
                }
                else if (a.SubItems[1].Text == "<PARENT>")
                {
                    this.path = this.path.Substring(0, this.path.LastIndexOf('\\'));
                    this.Populate();
                }
                else
                {
                    this.Insert(a);
                }
            }
        }

        private void listView2_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
        }

        private void listView2_DoubleClick(object sender, EventArgs e)
        {
            if (this.listView2.SelectedIndices.Count == 1)
            {
                this.listView2.Items.RemoveAt(this.listView2.SelectedIndices[0]);
            }
        }

        private void minimizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            base.WindowState = FormWindowState.Minimized;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView2.Items.Clear();
            this.path = Environment.CurrentDirectory;
            this.Populate();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView2.Items.Clear();
            if (!File.Exists("list.txt"))
            {
                MessageBox.Show("list.txt not found", "File not found!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                List<InitialFile> list = Core.ReadList(File.ReadAllText("list.txt"));
                for (int i = 0; i < list.Count; i++)
                {
                    ListViewItem a = new ListViewItem
                    {
                        Font = this.Font.Clone() as Font
                    };
                    FileInfo info = new FileInfo(list[i].strPath);
                    if (info.Exists)
                    {
                        a.Text = list[i].strPath;
                        a.SubItems.Add(string.Format("{0:F2}", ((float)info.Length) / 1024f) + "KB");
                        a.SubItems.Add(info.LastWriteTime.ToString());
                        this.Insert(a);
                    }
                }
            }
        }

        private void Populate()
        {
            this.listView1.Items.Clear();
            if (this.path != Environment.CurrentDirectory)
            {
                ListViewItem item;
                this.listView1.Items.Add(item = new ListViewItem(".."));
                item.SubItems.Add("<PARENT>");
                item.SubItems.Add("");
                item.BackColor = Color.Cyan;
            }
            DirectoryInfo info = new DirectoryInfo(this.path);
            foreach (DirectoryInfo info2 in info.GetDirectories())
            {
                this.dir(info2);
            }
            foreach (FileInfo info3 in info.GetFiles())
            {
                this.file(info3);
            }
        }

        private void Rebuild(object a, EventArgs e)
        {
            this.Populate();
        }

        private void remove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.listView2.SelectedIndices.Count; i++)
            {
                this.listView2.Items.RemoveAt(this.listView2.SelectedIndices[i--]);
            }
        }

        private void saveListAndCompressFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.saveListToolStripMenuItem_Click(sender, e);
            Core.CompressFile("list.txt");
            for (int i = 0; i < this.listView2.Items.Count; i++)
            {
                Core.CompressFile(this.listView2.Items[i].Text);
            }
        }

        private void saveListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<string> lstFiles = new List<string>();
            for (int i = 0; i < this.listView2.Items.Count; i++)
            {
                lstFiles.Add(this.listView2.Items[i].Text);
            }
            File.WriteAllText("list.txt", Core.CreateList(lstFiles));
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void Titanium_Load(object sender, EventArgs e)
        {
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private string path
        {
            get
            {
                return this.m_path;
            }
            set
            {
                this.m_path = this.fsw.Path = value;
            }
        }
    }
}