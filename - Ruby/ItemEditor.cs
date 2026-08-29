using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ruby;
using Ruby___Item_Editor.My;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor;

[DesignerGenerated]
public class ItemEditor : Form
{
  private IContainer components;
  [AccessedThroughProperty("StatusStrip1")]
  private StatusStrip _StatusStrip1;
  [AccessedThroughProperty("ToolStrip1")]
  private ToolStrip _ToolStrip1;
  [AccessedThroughProperty("Panel1")]
  private Panel _Panel1;
  [AccessedThroughProperty("ListView1")]
  private ListView _ListView1;
  [AccessedThroughProperty("ColumnHeader1")]
  private ColumnHeader _ColumnHeader1;
  [AccessedThroughProperty("Label1")]
  private Label _Label1;
  [AccessedThroughProperty("TB_ID")]
  private TextBox _TB_ID;
  [AccessedThroughProperty("TB_Name")]
  private TextBox _TB_Name;
  [AccessedThroughProperty("Label2")]
  private Label _Label2;
  [AccessedThroughProperty("Panel2")]
  private Panel _Panel2;
  [AccessedThroughProperty("Label4")]
  private Label _Label4;
  [AccessedThroughProperty("TB_Description")]
  private TextBox _TB_Description;
  [AccessedThroughProperty("Label3")]
  private Label _Label3;
  [AccessedThroughProperty("Label6")]
  private Label _Label6;
  [AccessedThroughProperty("Label5")]
  private Label _Label5;
  [AccessedThroughProperty("Label8")]
  private Label _Label8;
  [AccessedThroughProperty("Label7")]
  private Label _Label7;
  [AccessedThroughProperty("Label9")]
  private Label _Label9;
  [AccessedThroughProperty("Label10")]
  private Label _Label10;
  [AccessedThroughProperty("Label11")]
  private Label _Label11;
  [AccessedThroughProperty("Label12")]
  private Label _Label12;
  [AccessedThroughProperty("Label14")]
  private Label _Label14;
  [AccessedThroughProperty("Label13")]
  private Label _Label13;
  [AccessedThroughProperty("Panel3")]
  private Panel _Panel3;
  [AccessedThroughProperty("TabControl1")]
  private TabControl _TabControl1;
  [AccessedThroughProperty("TabPage1")]
  private TabPage _TabPage1;
  [AccessedThroughProperty("TabPage2")]
  private TabPage _TabPage2;
  [AccessedThroughProperty("Panel4")]
  private Panel _Panel4;
  [AccessedThroughProperty("Label15")]
  private Label _Label15;
  [AccessedThroughProperty("Label16")]
  private Label _Label16;
  [AccessedThroughProperty("TB_ICON")]
  private TextBox _TB_ICON;
  [AccessedThroughProperty("Label21")]
  private Label _Label21;
  [AccessedThroughProperty("Label22")]
  private Label _Label22;
  [AccessedThroughProperty("Label19")]
  private Label _Label19;
  [AccessedThroughProperty("Label20")]
  private Label _Label20;
  [AccessedThroughProperty("Label18")]
  private Label _Label18;
  [AccessedThroughProperty("Label17")]
  private Label _Label17;
  [AccessedThroughProperty("TabPage3")]
  private TabPage _TabPage3;
  [AccessedThroughProperty("TB_BLINKWING_ID")]
  private TextBox _TB_BLINKWING_ID;
  [AccessedThroughProperty("Label23")]
  private Label _Label23;
  [AccessedThroughProperty("TB_BLINKWING_Z")]
  private TextBox _TB_BLINKWING_Z;
  [AccessedThroughProperty("TB_BLINKWING_Y")]
  private TextBox _TB_BLINKWING_Y;
  [AccessedThroughProperty("Label24")]
  private Label _Label24;
  [AccessedThroughProperty("TB_BLINKWING_X")]
  private TextBox _TB_BLINKWING_X;
  [AccessedThroughProperty("Label25")]
  private Label _Label25;
  [AccessedThroughProperty("TB_BLINKWING_READY")]
  private TextBox _TB_BLINKWING_READY;
  [AccessedThroughProperty("Label26")]
  private Label _Label26;
  [AccessedThroughProperty("TB_BLINKWING_KEYWORD")]
  private TextBox _TB_BLINKWING_KEYWORD;
  [AccessedThroughProperty("GroupBox2")]
  private GroupBox _GroupBox2;
  [AccessedThroughProperty("Label27")]
  private Label _Label27;
  [AccessedThroughProperty("TB_TICKET_DURABILITY")]
  private TextBox _TB_TICKET_DURABILITY;
  [AccessedThroughProperty("GroupBox1")]
  private GroupBox _GroupBox1;
  [AccessedThroughProperty("TB_TICKET_X")]
  private TextBox _TB_TICKET_X;
  [AccessedThroughProperty("Label29")]
  private Label _Label29;
  [AccessedThroughProperty("Label28")]
  private Label _Label28;
  [AccessedThroughProperty("TB_TICKET_Y")]
  private TextBox _TB_TICKET_Y;
  [AccessedThroughProperty("TB_TICKET_Z")]
  private TextBox _TB_TICKET_Z;
  [AccessedThroughProperty("TB_TICKET_ID")]
  private TextBox _TB_TICKET_ID;
  [AccessedThroughProperty("Label30")]
  private Label _Label30;
  [AccessedThroughProperty("TB_MODEL")]
  private TextBox _TB_MODEL;
  [AccessedThroughProperty("CB_JOB")]
  private ComboBox _CB_JOB;
  [AccessedThroughProperty("CB_GENDER")]
  private ComboBox _CB_GENDER;
  [AccessedThroughProperty("NUD_PRICE")]
  private NumericUpDown _NUD_PRICE;
  [AccessedThroughProperty("CB_SHOPABLE")]
  private ComboBox _CB_SHOPABLE;
  [AccessedThroughProperty("NUD_LEVEL")]
  private NumericUpDown _NUD_LEVEL;
  [AccessedThroughProperty("NUD_MAXPACK")]
  private NumericUpDown _NUD_MAXPACK;
  [AccessedThroughProperty("Button2")]
  private Button _Button2;
  [AccessedThroughProperty("Button1")]
  private Button _Button1;
  [AccessedThroughProperty("ToolStripStatusLabel1")]
  private ToolStripStatusLabel _ToolStripStatusLabel1;
  [AccessedThroughProperty("ToolStripDropDownButton1")]
  private ToolStripDropDownButton _ToolStripDropDownButton1;
  [AccessedThroughProperty("SaveToolStripMenuItem")]
  private ToolStripMenuItem _SaveToolStripMenuItem;
  [AccessedThroughProperty("ToolStripSeparator1")]
  private ToolStripSeparator _ToolStripSeparator1;
  [AccessedThroughProperty("CloseToolStripMenuItem")]
  private ToolStripMenuItem _CloseToolStripMenuItem;
  [AccessedThroughProperty("ToolStripDropDownButton2")]
  private ToolStripDropDownButton _ToolStripDropDownButton2;
  [AccessedThroughProperty("SearchToolStripMenuItem")]
  private ToolStripMenuItem _SearchToolStripMenuItem;
  [AccessedThroughProperty("FindNextToolStripMenuItem")]
  private ToolStripMenuItem _FindNextToolStripMenuItem;
  [AccessedThroughProperty("ToolStripSeparator2")]
  private ToolStripSeparator _ToolStripSeparator2;
  [AccessedThroughProperty("AddToolStripMenuItem")]
  private ToolStripMenuItem _AddToolStripMenuItem;
  [AccessedThroughProperty("RemoveToolStripMenuItem")]
  private ToolStripMenuItem _RemoveToolStripMenuItem;
  [AccessedThroughProperty("CB_ATKSPEED")]
  private ComboBox _CB_ATKSPEED;
  [AccessedThroughProperty("NUD_ATK_MAX")]
  private NumericUpDown _NUD_ATK_MAX;
  [AccessedThroughProperty("NUD_ATK_MIN")]
  private NumericUpDown _NUD_ATK_MIN;
  [AccessedThroughProperty("NUD_RARITY")]
  private NumericUpDown _NUD_RARITY;
  [AccessedThroughProperty("CB_FLAG")]
  private ComboBox _CB_FLAG;
  [AccessedThroughProperty("CB_HANDED")]
  private ComboBox _CB_HANDED;
  [AccessedThroughProperty("NUD_DST_VALUE3")]
  private NumericUpDown _NUD_DST_VALUE3;
  [AccessedThroughProperty("NUD_DST_VALUE2")]
  private NumericUpDown _NUD_DST_VALUE2;
  [AccessedThroughProperty("NUD_DST_VALUE1")]
  private NumericUpDown _NUD_DST_VALUE1;
  [AccessedThroughProperty("CB_DST_EFFECT3")]
  private ComboBox _CB_DST_EFFECT3;
  [AccessedThroughProperty("CB_DST_EFFECT2")]
  private ComboBox _CB_DST_EFFECT2;
  [AccessedThroughProperty("CB_DST_EFFECT1")]
  private ComboBox _CB_DST_EFFECT1;
  private const string Version = "Beta 0.3";
  private int CurrentIndex;
  private Thread UpdateThread;
  private Thread ResourceThread;
  private bool IsSaving;
  private int SearchIndex;
  private string SearchWord;

  public ItemEditor()
  {
    this.FormClosing += new FormClosingEventHandler(this.ItemEditor_FormClosing);
    this.Load += new EventHandler(this.ItemEditor_Load);
    this.Shown += new EventHandler(this.ItemEditor_Shown);
    this.CurrentIndex = -1;
    this.UpdateThread = new Thread(new ThreadStart(this.CheckUpdate));
    this.ResourceThread = new Thread(new ThreadStart(this.TResource));
    this.IsSaving = false;
    this.SearchIndex = 0;
    this.SearchWord = (string) null;
    this.InitializeComponent();
  }

  [DebuggerNonUserCode]
  protected override void Dispose(bool disposing)
  {
    try
    {
      if (!disposing || this.components == null)
        return;
      this.components.Dispose();
    }
    finally
    {
      base.Dispose(disposing);
    }
  }

  [DebuggerStepThrough]
  private void InitializeComponent()
  {
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (ItemEditor));
    this.StatusStrip1 = new StatusStrip();
    this.ToolStripStatusLabel1 = new ToolStripStatusLabel();
    this.ToolStrip1 = new ToolStrip();
    this.ToolStripDropDownButton1 = new ToolStripDropDownButton();
    this.SaveToolStripMenuItem = new ToolStripMenuItem();
    this.ToolStripSeparator1 = new ToolStripSeparator();
    this.CloseToolStripMenuItem = new ToolStripMenuItem();
    this.ToolStripDropDownButton2 = new ToolStripDropDownButton();
    this.SearchToolStripMenuItem = new ToolStripMenuItem();
    this.FindNextToolStripMenuItem = new ToolStripMenuItem();
    this.ToolStripSeparator2 = new ToolStripSeparator();
    this.AddToolStripMenuItem = new ToolStripMenuItem();
    this.RemoveToolStripMenuItem = new ToolStripMenuItem();
    this.Panel1 = new Panel();
    this.ListView1 = new ListView();
    this.ColumnHeader1 = new ColumnHeader();
    this.Label1 = new Label();
    this.TB_ID = new TextBox();
    this.TB_Name = new TextBox();
    this.Label2 = new Label();
    this.Panel2 = new Panel();
    this.Panel4 = new Panel();
    this.TabControl1 = new TabControl();
    this.TabPage1 = new TabPage();
    this.CB_FLAG = new ComboBox();
    this.NUD_RARITY = new NumericUpDown();
    this.NUD_MAXPACK = new NumericUpDown();
    this.NUD_LEVEL = new NumericUpDown();
    this.CB_SHOPABLE = new ComboBox();
    this.NUD_PRICE = new NumericUpDown();
    this.CB_GENDER = new ComboBox();
    this.CB_JOB = new ComboBox();
    this.Label30 = new Label();
    this.TB_MODEL = new TextBox();
    this.Label16 = new Label();
    this.TB_ICON = new TextBox();
    this.Label13 = new Label();
    this.Label3 = new Label();
    this.Label12 = new Label();
    this.TB_Description = new TextBox();
    this.Label11 = new Label();
    this.Label4 = new Label();
    this.Label7 = new Label();
    this.Label10 = new Label();
    this.Label9 = new Label();
    this.Label8 = new Label();
    this.TabPage2 = new TabPage();
    this.CB_DST_EFFECT3 = new ComboBox();
    this.CB_DST_EFFECT2 = new ComboBox();
    this.CB_DST_EFFECT1 = new ComboBox();
    this.NUD_DST_VALUE3 = new NumericUpDown();
    this.NUD_DST_VALUE2 = new NumericUpDown();
    this.NUD_DST_VALUE1 = new NumericUpDown();
    this.CB_HANDED = new ComboBox();
    this.NUD_ATK_MAX = new NumericUpDown();
    this.NUD_ATK_MIN = new NumericUpDown();
    this.CB_ATKSPEED = new ComboBox();
    this.Label21 = new Label();
    this.Label22 = new Label();
    this.Label19 = new Label();
    this.Label20 = new Label();
    this.Label18 = new Label();
    this.Label17 = new Label();
    this.Label15 = new Label();
    this.Label14 = new Label();
    this.Label5 = new Label();
    this.Label6 = new Label();
    this.TabPage3 = new TabPage();
    this.GroupBox2 = new GroupBox();
    this.TB_TICKET_X = new TextBox();
    this.Label29 = new Label();
    this.Label28 = new Label();
    this.TB_TICKET_Y = new TextBox();
    this.Label27 = new Label();
    this.TB_TICKET_Z = new TextBox();
    this.TB_TICKET_ID = new TextBox();
    this.TB_TICKET_DURABILITY = new TextBox();
    this.GroupBox1 = new GroupBox();
    this.Label23 = new Label();
    this.Label26 = new Label();
    this.TB_BLINKWING_ID = new TextBox();
    this.TB_BLINKWING_KEYWORD = new TextBox();
    this.TB_BLINKWING_X = new TextBox();
    this.TB_BLINKWING_READY = new TextBox();
    this.Label24 = new Label();
    this.Label25 = new Label();
    this.TB_BLINKWING_Y = new TextBox();
    this.TB_BLINKWING_Z = new TextBox();
    this.Panel3 = new Panel();
    this.Button2 = new Button();
    this.Button1 = new Button();
    this.StatusStrip1.SuspendLayout();
    this.ToolStrip1.SuspendLayout();
    this.Panel1.SuspendLayout();
    this.Panel2.SuspendLayout();
    this.Panel4.SuspendLayout();
    this.TabControl1.SuspendLayout();
    this.TabPage1.SuspendLayout();
    this.NUD_RARITY.BeginInit();
    this.NUD_MAXPACK.BeginInit();
    this.NUD_LEVEL.BeginInit();
    this.NUD_PRICE.BeginInit();
    this.TabPage2.SuspendLayout();
    this.NUD_DST_VALUE3.BeginInit();
    this.NUD_DST_VALUE2.BeginInit();
    this.NUD_DST_VALUE1.BeginInit();
    this.NUD_ATK_MAX.BeginInit();
    this.NUD_ATK_MIN.BeginInit();
    this.TabPage3.SuspendLayout();
    this.GroupBox2.SuspendLayout();
    this.GroupBox1.SuspendLayout();
    this.Panel3.SuspendLayout();
    this.SuspendLayout();
    this.StatusStrip1.BackColor = Color.DodgerBlue;
    this.StatusStrip1.Items.AddRange(new ToolStripItem[1]
    {
      (ToolStripItem) this.ToolStripStatusLabel1
    });
    StatusStrip statusStrip1_1 = this.StatusStrip1;
    Point point1 = new Point(0, 334);
    Point point2 = point1;
    statusStrip1_1.Location = point2;
    this.StatusStrip1.Name = "StatusStrip1";
    StatusStrip statusStrip1_2 = this.StatusStrip1;
    Size size1 = new Size(455, 22);
    Size size2 = size1;
    statusStrip1_2.Size = size2;
    this.StatusStrip1.TabIndex = 0;
    this.StatusStrip1.Text = "StatusStrip1";
    this.ToolStripStatusLabel1.ForeColor = Color.White;
    this.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
    ToolStripStatusLabel stripStatusLabel1 = this.ToolStripStatusLabel1;
    size1 = new Size(50, 17);
    Size size3 = size1;
    stripStatusLabel1.Size = size3;
    this.ToolStripStatusLabel1.Text = "Loading";
    this.ToolStrip1.Items.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.ToolStripDropDownButton1,
      (ToolStripItem) this.ToolStripDropDownButton2
    });
    ToolStrip toolStrip1_1 = this.ToolStrip1;
    point1 = new Point(0, 0);
    Point point3 = point1;
    toolStrip1_1.Location = point3;
    this.ToolStrip1.Name = "ToolStrip1";
    this.ToolStrip1.RenderMode = ToolStripRenderMode.System;
    ToolStrip toolStrip1_2 = this.ToolStrip1;
    size1 = new Size(455, 25);
    Size size4 = size1;
    toolStrip1_2.Size = size4;
    this.ToolStrip1.TabIndex = 1;
    this.ToolStrip1.Text = "ToolStrip1";
    this.ToolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
    this.ToolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[3]
    {
      (ToolStripItem) this.SaveToolStripMenuItem,
      (ToolStripItem) this.ToolStripSeparator1,
      (ToolStripItem) this.CloseToolStripMenuItem
    });
    this.ToolStripDropDownButton1.Image = (Image) componentResourceManager.GetObject("ToolStripDropDownButton1.Image");
    this.ToolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
    this.ToolStripDropDownButton1.Name = "ToolStripDropDownButton1";
    ToolStripDropDownButton stripDropDownButton1 = this.ToolStripDropDownButton1;
    size1 = new Size(51, 22);
    Size size5 = size1;
    stripDropDownButton1.Size = size5;
    this.ToolStripDropDownButton1.Text = "Menu";
    this.SaveToolStripMenuItem.Name = "SaveToolStripMenuItem";
    this.SaveToolStripMenuItem.ShortcutKeys = Keys.S | Keys.Control;
    ToolStripMenuItem toolStripMenuItem1 = this.SaveToolStripMenuItem;
    size1 = new Size(145, 22);
    Size size6 = size1;
    toolStripMenuItem1.Size = size6;
    this.SaveToolStripMenuItem.Text = "Save";
    this.ToolStripSeparator1.Name = "ToolStripSeparator1";
    ToolStripSeparator toolStripSeparator1 = this.ToolStripSeparator1;
    size1 = new Size(142, 6);
    Size size7 = size1;
    toolStripSeparator1.Size = size7;
    this.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem";
    this.CloseToolStripMenuItem.ShortcutKeys = Keys.F4 | Keys.Alt;
    ToolStripMenuItem toolStripMenuItem2 = this.CloseToolStripMenuItem;
    size1 = new Size(145, 22);
    Size size8 = size1;
    toolStripMenuItem2.Size = size8;
    this.CloseToolStripMenuItem.Text = "Close";
    this.ToolStripDropDownButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
    this.ToolStripDropDownButton2.DropDownItems.AddRange(new ToolStripItem[5]
    {
      (ToolStripItem) this.SearchToolStripMenuItem,
      (ToolStripItem) this.FindNextToolStripMenuItem,
      (ToolStripItem) this.ToolStripSeparator2,
      (ToolStripItem) this.AddToolStripMenuItem,
      (ToolStripItem) this.RemoveToolStripMenuItem
    });
    this.ToolStripDropDownButton2.Image = (Image) componentResourceManager.GetObject("ToolStripDropDownButton2.Image");
    this.ToolStripDropDownButton2.ImageTransparentColor = Color.Magenta;
    this.ToolStripDropDownButton2.Name = "ToolStripDropDownButton2";
    ToolStripDropDownButton stripDropDownButton2 = this.ToolStripDropDownButton2;
    size1 = new Size(44, 22);
    Size size9 = size1;
    stripDropDownButton2.Size = size9;
    this.ToolStripDropDownButton2.Text = "Item";
    this.SearchToolStripMenuItem.Name = "SearchToolStripMenuItem";
    this.SearchToolStripMenuItem.ShortcutKeys = Keys.F | Keys.Control;
    ToolStripMenuItem toolStripMenuItem3 = this.SearchToolStripMenuItem;
    size1 = new Size(151, 22);
    Size size10 = size1;
    toolStripMenuItem3.Size = size10;
    this.SearchToolStripMenuItem.Text = "Search";
    this.FindNextToolStripMenuItem.Name = "FindNextToolStripMenuItem";
    this.FindNextToolStripMenuItem.ShortcutKeys = Keys.F3;
    ToolStripMenuItem toolStripMenuItem4 = this.FindNextToolStripMenuItem;
    size1 = new Size(151, 22);
    Size size11 = size1;
    toolStripMenuItem4.Size = size11;
    this.FindNextToolStripMenuItem.Text = "Find Next";
    this.ToolStripSeparator2.Name = "ToolStripSeparator2";
    ToolStripSeparator toolStripSeparator2 = this.ToolStripSeparator2;
    size1 = new Size(148, 6);
    Size size12 = size1;
    toolStripSeparator2.Size = size12;
    this.AddToolStripMenuItem.Enabled = false;
    this.AddToolStripMenuItem.Name = "AddToolStripMenuItem";
    ToolStripMenuItem toolStripMenuItem5 = this.AddToolStripMenuItem;
    size1 = new Size(151, 22);
    Size size13 = size1;
    toolStripMenuItem5.Size = size13;
    this.AddToolStripMenuItem.Text = "Add";
    this.RemoveToolStripMenuItem.Name = "RemoveToolStripMenuItem";
    ToolStripMenuItem toolStripMenuItem6 = this.RemoveToolStripMenuItem;
    size1 = new Size(151, 22);
    Size size14 = size1;
    toolStripMenuItem6.Size = size14;
    this.RemoveToolStripMenuItem.Text = "Remove";
    this.Panel1.Controls.Add((Control) this.ListView1);
    this.Panel1.Dock = DockStyle.Left;
    Panel panel1_1 = this.Panel1;
    point1 = new Point(0, 25);
    Point point4 = point1;
    panel1_1.Location = point4;
    this.Panel1.Name = "Panel1";
    Panel panel1_2 = this.Panel1;
    size1 = new Size(200, 309);
    Size size15 = size1;
    panel1_2.Size = size15;
    this.Panel1.TabIndex = 2;
    this.ListView1.Columns.AddRange(new ColumnHeader[1]
    {
      this.ColumnHeader1
    });
    this.ListView1.Dock = DockStyle.Fill;
    this.ListView1.FullRowSelect = true;
    this.ListView1.GridLines = true;
    this.ListView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
    ListView listView1_1 = this.ListView1;
    point1 = new Point(0, 0);
    Point point5 = point1;
    listView1_1.Location = point5;
    this.ListView1.MultiSelect = false;
    this.ListView1.Name = "ListView1";
    ListView listView1_2 = this.ListView1;
    size1 = new Size(200, 309);
    Size size16 = size1;
    listView1_2.Size = size16;
    this.ListView1.TabIndex = 1;
    this.ListView1.UseCompatibleStateImageBehavior = false;
    this.ListView1.View = View.Details;
    this.ColumnHeader1.Text = "Item List";
    this.ColumnHeader1.Width = 179;
    this.Label1.AutoSize = true;
    Label label1_1 = this.Label1;
    point1 = new Point(8, 9);
    Point point6 = point1;
    label1_1.Location = point6;
    this.Label1.Name = "Label1";
    Label label1_2 = this.Label1;
    size1 = new Size(21, 13);
    Size size17 = size1;
    label1_2.Size = size17;
    this.Label1.TabIndex = 3;
    this.Label1.Text = "ID:";
    this.TB_ID.Enabled = false;
    TextBox tbId1 = this.TB_ID;
    point1 = new Point(73, 6);
    Point point7 = point1;
    tbId1.Location = point7;
    this.TB_ID.Name = "TB_ID";
    TextBox tbId2 = this.TB_ID;
    size1 = new Size(71, 20);
    Size size18 = size1;
    tbId2.Size = size18;
    this.TB_ID.TabIndex = 4;
    this.TB_ID.TextAlign = HorizontalAlignment.Center;
    TextBox tbName1 = this.TB_Name;
    point1 = new Point(73, 32 /*0x20*/);
    Point point8 = point1;
    tbName1.Location = point8;
    this.TB_Name.Name = "TB_Name";
    TextBox tbName2 = this.TB_Name;
    size1 = new Size(161, 20);
    Size size19 = size1;
    tbName2.Size = size19;
    this.TB_Name.TabIndex = 5;
    this.Label2.AutoSize = true;
    Label label2_1 = this.Label2;
    point1 = new Point(8, 35);
    Point point9 = point1;
    label2_1.Location = point9;
    this.Label2.Name = "Label2";
    Label label2_2 = this.Label2;
    size1 = new Size(38, 13);
    Size size20 = size1;
    label2_2.Size = size20;
    this.Label2.TabIndex = 6;
    this.Label2.Text = "Name:";
    this.Panel2.Controls.Add((Control) this.Panel4);
    this.Panel2.Controls.Add((Control) this.Panel3);
    this.Panel2.Dock = DockStyle.Fill;
    Panel panel2_1 = this.Panel2;
    point1 = new Point(200, 25);
    Point point10 = point1;
    panel2_1.Location = point10;
    this.Panel2.Name = "Panel2";
    Panel panel2_2 = this.Panel2;
    size1 = new Size((int) byte.MaxValue, 309);
    Size size21 = size1;
    panel2_2.Size = size21;
    this.Panel2.TabIndex = 7;
    this.Panel4.Controls.Add((Control) this.TabControl1);
    this.Panel4.Dock = DockStyle.Fill;
    Panel panel4_1 = this.Panel4;
    point1 = new Point(0, 0);
    Point point11 = point1;
    panel4_1.Location = point11;
    this.Panel4.Name = "Panel4";
    Panel panel4_2 = this.Panel4;
    size1 = new Size((int) byte.MaxValue, 268);
    Size size22 = size1;
    panel4_2.Size = size22;
    this.Panel4.TabIndex = 37;
    this.TabControl1.Controls.Add((Control) this.TabPage1);
    this.TabControl1.Controls.Add((Control) this.TabPage2);
    this.TabControl1.Controls.Add((Control) this.TabPage3);
    this.TabControl1.Dock = DockStyle.Fill;
    TabControl tabControl1_1 = this.TabControl1;
    point1 = new Point(0, 0);
    Point point12 = point1;
    tabControl1_1.Location = point12;
    this.TabControl1.Name = "TabControl1";
    this.TabControl1.SelectedIndex = 0;
    TabControl tabControl1_2 = this.TabControl1;
    size1 = new Size((int) byte.MaxValue, 268);
    Size size23 = size1;
    tabControl1_2.Size = size23;
    this.TabControl1.TabIndex = 35;
    this.TabPage1.Controls.Add((Control) this.CB_FLAG);
    this.TabPage1.Controls.Add((Control) this.NUD_RARITY);
    this.TabPage1.Controls.Add((Control) this.NUD_MAXPACK);
    this.TabPage1.Controls.Add((Control) this.NUD_LEVEL);
    this.TabPage1.Controls.Add((Control) this.CB_SHOPABLE);
    this.TabPage1.Controls.Add((Control) this.NUD_PRICE);
    this.TabPage1.Controls.Add((Control) this.CB_GENDER);
    this.TabPage1.Controls.Add((Control) this.CB_JOB);
    this.TabPage1.Controls.Add((Control) this.Label30);
    this.TabPage1.Controls.Add((Control) this.TB_MODEL);
    this.TabPage1.Controls.Add((Control) this.Label16);
    this.TabPage1.Controls.Add((Control) this.TB_ICON);
    this.TabPage1.Controls.Add((Control) this.Label1);
    this.TabPage1.Controls.Add((Control) this.TB_Name);
    this.TabPage1.Controls.Add((Control) this.Label2);
    this.TabPage1.Controls.Add((Control) this.Label13);
    this.TabPage1.Controls.Add((Control) this.TB_ID);
    this.TabPage1.Controls.Add((Control) this.Label3);
    this.TabPage1.Controls.Add((Control) this.Label12);
    this.TabPage1.Controls.Add((Control) this.TB_Description);
    this.TabPage1.Controls.Add((Control) this.Label11);
    this.TabPage1.Controls.Add((Control) this.Label4);
    this.TabPage1.Controls.Add((Control) this.Label7);
    this.TabPage1.Controls.Add((Control) this.Label10);
    this.TabPage1.Controls.Add((Control) this.Label9);
    this.TabPage1.Controls.Add((Control) this.Label8);
    TabPage tabPage1_1 = this.TabPage1;
    point1 = new Point(4, 22);
    Point point13 = point1;
    tabPage1_1.Location = point13;
    this.TabPage1.Name = "TabPage1";
    TabPage tabPage1_2 = this.TabPage1;
    Padding padding1 = new Padding(3);
    Padding padding2 = padding1;
    tabPage1_2.Padding = padding2;
    TabPage tabPage1_3 = this.TabPage1;
    size1 = new Size(247, 242);
    Size size24 = size1;
    tabPage1_3.Size = size24;
    this.TabPage1.TabIndex = 0;
    this.TabPage1.Text = "General";
    this.TabPage1.UseVisualStyleBackColor = true;
    this.CB_FLAG.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_FLAG.DropDownWidth = 100;
    this.CB_FLAG.FormattingEnabled = true;
    this.CB_FLAG.Items.AddRange(new object[3]
    {
      (object) "None",
      (object) "Event",
      (object) "Soulbind"
    });
    ComboBox cbFlag1 = this.CB_FLAG;
    point1 = new Point(179, 163);
    Point point14 = point1;
    cbFlag1.Location = point14;
    this.CB_FLAG.Name = "CB_FLAG";
    ComboBox cbFlag2 = this.CB_FLAG;
    size1 = new Size(55, 21);
    Size size25 = size1;
    cbFlag2.Size = size25;
    this.CB_FLAG.TabIndex = 87;
    NumericUpDown nudRarity1 = this.NUD_RARITY;
    point1 = new Point(179, 138);
    Point point15 = point1;
    nudRarity1.Location = point15;
    NumericUpDown nudRarity2 = this.NUD_RARITY;
    Decimal num1 = new Decimal(new int[4]{ 999, 0, 0, 0 });
    Decimal num2 = num1;
    nudRarity2.Maximum = num2;
    this.NUD_RARITY.Name = "NUD_RARITY";
    NumericUpDown nudRarity3 = this.NUD_RARITY;
    size1 = new Size(55, 20);
    Size size26 = size1;
    nudRarity3.Size = size26;
    this.NUD_RARITY.TabIndex = 86;
    this.NUD_RARITY.TextAlign = HorizontalAlignment.Center;
    this.NUD_RARITY.ThousandsSeparator = true;
    NumericUpDown nudMaxpack1 = this.NUD_MAXPACK;
    point1 = new Point(73, 164);
    Point point16 = point1;
    nudMaxpack1.Location = point16;
    NumericUpDown nudMaxpack2 = this.NUD_MAXPACK;
    num1 = new Decimal(new int[4]{ 99999, 0, 0, 0 });
    Decimal num3 = num1;
    nudMaxpack2.Maximum = num3;
    NumericUpDown nudMaxpack3 = this.NUD_MAXPACK;
    num1 = new Decimal(new int[4]{ 1, 0, 0, 0 });
    Decimal num4 = num1;
    nudMaxpack3.Minimum = num4;
    this.NUD_MAXPACK.Name = "NUD_MAXPACK";
    NumericUpDown nudMaxpack4 = this.NUD_MAXPACK;
    size1 = new Size(55, 20);
    Size size27 = size1;
    nudMaxpack4.Size = size27;
    this.NUD_MAXPACK.TabIndex = 85;
    this.NUD_MAXPACK.TextAlign = HorizontalAlignment.Center;
    this.NUD_MAXPACK.ThousandsSeparator = true;
    NumericUpDown nudMaxpack5 = this.NUD_MAXPACK;
    num1 = new Decimal(new int[4]{ 1, 0, 0, 0 });
    Decimal num5 = num1;
    nudMaxpack5.Value = num5;
    NumericUpDown nudLevel1 = this.NUD_LEVEL;
    point1 = new Point(190, 7);
    Point point17 = point1;
    nudLevel1.Location = point17;
    NumericUpDown nudLevel2 = this.NUD_LEVEL;
    num1 = new Decimal(new int[4]{ 999, 0, 0, 0 });
    Decimal num6 = num1;
    nudLevel2.Maximum = num6;
    this.NUD_LEVEL.Name = "NUD_LEVEL";
    NumericUpDown nudLevel3 = this.NUD_LEVEL;
    size1 = new Size(44, 20);
    Size size28 = size1;
    nudLevel3.Size = size28;
    this.NUD_LEVEL.TabIndex = 84;
    this.NUD_LEVEL.TextAlign = HorizontalAlignment.Center;
    this.NUD_LEVEL.ThousandsSeparator = true;
    this.CB_SHOPABLE.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_SHOPABLE.DropDownWidth = 100;
    this.CB_SHOPABLE.FormattingEnabled = true;
    this.CB_SHOPABLE.Items.AddRange(new object[2]
    {
      (object) "No",
      (object) "Yes"
    });
    ComboBox cbShopable1 = this.CB_SHOPABLE;
    point1 = new Point(73, 137);
    Point point18 = point1;
    cbShopable1.Location = point18;
    this.CB_SHOPABLE.Name = "CB_SHOPABLE";
    ComboBox cbShopable2 = this.CB_SHOPABLE;
    size1 = new Size(55, 21);
    Size size29 = size1;
    cbShopable2.Size = size29;
    this.CB_SHOPABLE.TabIndex = 83;
    NumericUpDown nudPrice1 = this.NUD_PRICE;
    point1 = new Point(73, 86);
    Point point19 = point1;
    nudPrice1.Location = point19;
    NumericUpDown nudPrice2 = this.NUD_PRICE;
    num1 = new Decimal(new int[4]{ int.MaxValue, 0, 0, 0 });
    Decimal num7 = num1;
    nudPrice2.Maximum = num7;
    this.NUD_PRICE.Name = "NUD_PRICE";
    NumericUpDown nudPrice3 = this.NUD_PRICE;
    size1 = new Size(161, 20);
    Size size30 = size1;
    nudPrice3.Size = size30;
    this.NUD_PRICE.TabIndex = 82;
    this.NUD_PRICE.TextAlign = HorizontalAlignment.Center;
    this.NUD_PRICE.ThousandsSeparator = true;
    this.CB_GENDER.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_GENDER.DropDownWidth = 100;
    this.CB_GENDER.FormattingEnabled = true;
    this.CB_GENDER.Items.AddRange(new object[3]
    {
      (object) "Male",
      (object) "Female",
      (object) "Sexless"
    });
    ComboBox cbGender1 = this.CB_GENDER;
    point1 = new Point(73, 111);
    Point point20 = point1;
    cbGender1.Location = point20;
    this.CB_GENDER.Name = "CB_GENDER";
    ComboBox cbGender2 = this.CB_GENDER;
    size1 = new Size(55, 21);
    Size size31 = size1;
    cbGender2.Size = size31;
    this.CB_GENDER.TabIndex = 81;
    this.CB_JOB.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_JOB.DropDownWidth = 125;
    this.CB_JOB.FormattingEnabled = true;
    this.CB_JOB.Items.AddRange(new object[38]
    {
      (object) "All",
      (object) "Vagrant",
      (object) "Mercenary",
      (object) "Assist",
      (object) "Acrobat",
      (object) "Magician",
      (object) "Knight",
      (object) "Blade",
      (object) "Jester",
      (object) "Ranger",
      (object) "Ringmaster",
      (object) "Billposter",
      (object) "Psykeeper",
      (object) "Elementor",
      (object) "Knight (Master)",
      (object) "Blade (Master)",
      (object) "Jester (Master)",
      (object) "Ranger (Master)",
      (object) "Ringmaster (Master)",
      (object) "Billposter (Master)",
      (object) "Psykeeper (Master)",
      (object) "Elementor (Master)",
      (object) "Knight (Hero)",
      (object) "Blade (Hero)",
      (object) "Jester (Hero)",
      (object) "Ranger (Hero)",
      (object) "Ringmaster (Hero)",
      (object) "Billposter (Hero)",
      (object) "Psykeeper (Hero)",
      (object) "Elementor (Hero)",
      (object) "Templar",
      (object) "Slayer",
      (object) "Harlequin",
      (object) "Crackshooter",
      (object) "Seraph",
      (object) "Force Master",
      (object) "Mentalist",
      (object) "Arcanist"
    });
    ComboBox cbJob1 = this.CB_JOB;
    point1 = new Point(179, 110);
    Point point21 = point1;
    cbJob1.Location = point21;
    this.CB_JOB.Name = "CB_JOB";
    ComboBox cbJob2 = this.CB_JOB;
    size1 = new Size(55, 21);
    Size size32 = size1;
    cbJob2.Size = size32;
    this.CB_JOB.TabIndex = 80 /*0x50*/;
    this.Label30.AutoSize = true;
    Label label30_1 = this.Label30;
    point1 = new Point(8, 218);
    Point point22 = point1;
    label30_1.Location = point22;
    this.Label30.Name = "Label30";
    Label label30_2 = this.Label30;
    size1 = new Size(39, 13);
    Size size33 = size1;
    label30_2.Size = size33;
    this.Label30.TabIndex = 36;
    this.Label30.Text = "Model:";
    TextBox tbModel1 = this.TB_MODEL;
    point1 = new Point(73, 215);
    Point point23 = point1;
    tbModel1.Location = point23;
    this.TB_MODEL.Name = "TB_MODEL";
    TextBox tbModel2 = this.TB_MODEL;
    size1 = new Size(160 /*0xA0*/, 20);
    Size size34 = size1;
    tbModel2.Size = size34;
    this.TB_MODEL.TabIndex = 35;
    this.TB_MODEL.TextAlign = HorizontalAlignment.Center;
    this.Label16.AutoSize = true;
    Label label16_1 = this.Label16;
    point1 = new Point(8, 192 /*0xC0*/);
    Point point24 = point1;
    label16_1.Location = point24;
    this.Label16.Name = "Label16";
    Label label16_2 = this.Label16;
    size1 = new Size(31 /*0x1F*/, 13);
    Size size35 = size1;
    label16_2.Size = size35;
    this.Label16.TabIndex = 34;
    this.Label16.Text = "Icon:";
    TextBox tbIcon1 = this.TB_ICON;
    point1 = new Point(73, 189);
    Point point25 = point1;
    tbIcon1.Location = point25;
    this.TB_ICON.Name = "TB_ICON";
    TextBox tbIcon2 = this.TB_ICON;
    size1 = new Size(160 /*0xA0*/, 20);
    Size size36 = size1;
    tbIcon2.Size = size36;
    this.TB_ICON.TabIndex = 33;
    this.TB_ICON.TextAlign = HorizontalAlignment.Center;
    this.Label13.AutoSize = true;
    Label label13_1 = this.Label13;
    point1 = new Point(136, 166);
    Point point26 = point1;
    label13_1.Location = point26;
    this.Label13.Name = "Label13";
    Label label13_2 = this.Label13;
    size1 = new Size(30, 13);
    Size size37 = size1;
    label13_2.Size = size37;
    this.Label13.TabIndex = 32 /*0x20*/;
    this.Label13.Text = "Flag:";
    this.Label3.AutoSize = true;
    Label label3_1 = this.Label3;
    point1 = new Point(8, 61);
    Point point27 = point1;
    label3_1.Location = point27;
    this.Label3.Name = "Label3";
    Label label3_2 = this.Label3;
    size1 = new Size(63 /*0x3F*/, 13);
    Size size38 = size1;
    label3_2.Size = size38;
    this.Label3.TabIndex = 7;
    this.Label3.Text = "Description:";
    this.Label12.AutoSize = true;
    Label label12_1 = this.Label12;
    point1 = new Point(8, 166);
    Point point28 = point1;
    label12_1.Location = point28;
    this.Label12.Name = "Label12";
    Label label12_2 = this.Label12;
    size1 = new Size(58, 13);
    Size size39 = size1;
    label12_2.Size = size39;
    this.Label12.TabIndex = 30;
    this.Label12.Text = "Max Pack:";
    TextBox tbDescription1 = this.TB_Description;
    point1 = new Point(73, 58);
    Point point29 = point1;
    tbDescription1.Location = point29;
    this.TB_Description.Name = "TB_Description";
    TextBox tbDescription2 = this.TB_Description;
    size1 = new Size(161, 20);
    Size size40 = size1;
    tbDescription2.Size = size40;
    this.TB_Description.TabIndex = 8;
    this.Label11.AutoSize = true;
    Label label11_1 = this.Label11;
    point1 = new Point(136, 140);
    Point point30 = point1;
    label11_1.Location = point30;
    this.Label11.Name = "Label11";
    Label label11_2 = this.Label11;
    size1 = new Size(37, 13);
    Size size41 = size1;
    label11_2.Size = size41;
    this.Label11.TabIndex = 28;
    this.Label11.Text = "Rarity:";
    this.Label4.AutoSize = true;
    Label label4_1 = this.Label4;
    point1 = new Point(150, 9);
    Point point31 = point1;
    label4_1.Location = point31;
    this.Label4.Name = "Label4";
    Label label4_2 = this.Label4;
    size1 = new Size(36, 13);
    Size size42 = size1;
    label4_2.Size = size42;
    this.Label4.TabIndex = 10;
    this.Label4.Text = "Level:";
    this.Label7.AutoSize = true;
    Label label7_1 = this.Label7;
    point1 = new Point(8, 88);
    Point point32 = point1;
    label7_1.Location = point32;
    this.Label7.Name = "Label7";
    Label label7_2 = this.Label7;
    size1 = new Size(34, 13);
    Size size43 = size1;
    label7_2.Size = size43;
    this.Label7.TabIndex = 16 /*0x10*/;
    this.Label7.Text = "Price:";
    this.Label10.AutoSize = true;
    Label label10_1 = this.Label10;
    point1 = new Point(8, 140);
    Point point33 = point1;
    label10_1.Location = point33;
    this.Label10.Name = "Label10";
    Label label10_2 = this.Label10;
    size1 = new Size(55, 13);
    Size size44 = size1;
    label10_2.Size = size44;
    this.Label10.TabIndex = 26;
    this.Label10.Text = "Shopable:";
    this.Label9.AutoSize = true;
    Label label9_1 = this.Label9;
    point1 = new Point(8, 114);
    Point point34 = point1;
    label9_1.Location = point34;
    this.Label9.Name = "Label9";
    Label label9_2 = this.Label9;
    size1 = new Size(45, 13);
    Size size45 = size1;
    label9_2.Size = size45;
    this.Label9.TabIndex = 20;
    this.Label9.Text = "Gender:";
    this.Label8.AutoSize = true;
    Label label8_1 = this.Label8;
    point1 = new Point(136, 113);
    Point point35 = point1;
    label8_1.Location = point35;
    this.Label8.Name = "Label8";
    Label label8_2 = this.Label8;
    size1 = new Size(27, 13);
    Size size46 = size1;
    label8_2.Size = size46;
    this.Label8.TabIndex = 17;
    this.Label8.Text = "Job:";
    this.TabPage2.Controls.Add((Control) this.CB_DST_EFFECT3);
    this.TabPage2.Controls.Add((Control) this.CB_DST_EFFECT2);
    this.TabPage2.Controls.Add((Control) this.CB_DST_EFFECT1);
    this.TabPage2.Controls.Add((Control) this.NUD_DST_VALUE3);
    this.TabPage2.Controls.Add((Control) this.NUD_DST_VALUE2);
    this.TabPage2.Controls.Add((Control) this.NUD_DST_VALUE1);
    this.TabPage2.Controls.Add((Control) this.CB_HANDED);
    this.TabPage2.Controls.Add((Control) this.NUD_ATK_MAX);
    this.TabPage2.Controls.Add((Control) this.NUD_ATK_MIN);
    this.TabPage2.Controls.Add((Control) this.CB_ATKSPEED);
    this.TabPage2.Controls.Add((Control) this.Label21);
    this.TabPage2.Controls.Add((Control) this.Label22);
    this.TabPage2.Controls.Add((Control) this.Label19);
    this.TabPage2.Controls.Add((Control) this.Label20);
    this.TabPage2.Controls.Add((Control) this.Label18);
    this.TabPage2.Controls.Add((Control) this.Label17);
    this.TabPage2.Controls.Add((Control) this.Label15);
    this.TabPage2.Controls.Add((Control) this.Label14);
    this.TabPage2.Controls.Add((Control) this.Label5);
    this.TabPage2.Controls.Add((Control) this.Label6);
    TabPage tabPage2_1 = this.TabPage2;
    point1 = new Point(4, 22);
    Point point36 = point1;
    tabPage2_1.Location = point36;
    this.TabPage2.Name = "TabPage2";
    TabPage tabPage2_2 = this.TabPage2;
    padding1 = new Padding(3);
    Padding padding3 = padding1;
    tabPage2_2.Padding = padding3;
    TabPage tabPage2_3 = this.TabPage2;
    size1 = new Size(247, 242);
    Size size47 = size1;
    tabPage2_3.Size = size47;
    this.TabPage2.TabIndex = 1;
    this.TabPage2.Text = "Weapon / Shield";
    this.TabPage2.UseVisualStyleBackColor = true;
    this.CB_DST_EFFECT3.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_DST_EFFECT3.DropDownWidth = 200;
    this.CB_DST_EFFECT3.FormattingEnabled = true;
    this.CB_DST_EFFECT3.Items.AddRange(new object[123]
    {
      (object) "None",
      (object) "DST_STR",
      (object) "DST_DEX",
      (object) "DST_INT",
      (object) "DST_STA",
      (object) "DST_YOY_DMG",
      (object) "DST_BOW_DMG",
      (object) "DST_CHR_RANGE",
      (object) "DST_BLOCK_RANGE",
      (object) "DST_CHR_CHANCECRITICAL",
      (object) "DST_CHR_BLEEDING",
      (object) "DST_SPEED",
      (object) "DST_ABILITY_MIN",
      (object) "DST_ABILITY_MAX",
      (object) "DST_BLOCK_MELEE",
      (object) "DST_MASTRY_EARTH",
      (object) "DST_STOP_MOVEMENT",
      (object) "DST_MASTRY_FIRE",
      (object) "DST_MASTRY_WATER",
      (object) "DST_MASTRY_ELECTRICITY",
      (object) "DST_MASTRY_WIND",
      (object) "DST_KNUCKLE_DMG",
      (object) "DST_PVP_DMG_RATE",
      (object) "DST_ATTACKSPEED",
      (object) "DST_SWD_DMG",
      (object) "DST_ADJDEF",
      (object) "DST_RESIST_MAGIC",
      (object) "DST_RESIST_ELECTRICITY",
      (object) "DST_REFLECT_DAMAGE",
      (object) "DST_RESIST_FIRE",
      (object) "DST_RESIST_WIND",
      (object) "DST_RESIST_WATER",
      (object) "DST_RESIST_EARTH",
      (object) "DST_AXE_DMG",
      (object) "DST_HP_MAX",
      (object) "DST_MP_MAX",
      (object) "DST_FP_MAX",
      (object) "DST_HP",
      (object) "DST_MP",
      (object) "DST_FP",
      (object) "DST_HP_RECOVERY",
      (object) "DST_MP_RECOVERY",
      (object) "DST_FP_RECOVERY",
      (object) "DST_KILL_HP",
      (object) "DST_KILL_MP",
      (object) "DST_KILL_FP",
      (object) "DST_ADJ_HITRATE",
      (object) "DST_CLEARBUFF",
      (object) "DST_CHR_STEALHP_IMM",
      (object) "DST_ATTACKSPEED_RATE",
      (object) "DST_HP_MAX_RATE",
      (object) "DST_MP_MAX_RATE",
      (object) "DST_FP_MAX_RATE",
      (object) "DST_CHR_WEAEATKCHANGE",
      (object) "DST_CHR_STEALHP",
      (object) "DST_CHR_CHANCESTUN",
      (object) "DST_AUTOHP",
      (object) "DST_CHR_CHANCEDARK",
      (object) "DST_CHR_CHANCEPOISON",
      (object) "DST_IMMUNITY",
      (object) "DST_ADDMAGIC",
      (object) "DST_CHR_DMG",
      (object) "DST_CHRSTATE",
      (object) "DST_PARRY",
      (object) "DST_ATKPOWER_RATE",
      (object) "DST_EXPERIENCE",
      (object) "DST_JUMPING",
      (object) "DST_CHR_CHANCESTEALHP",
      (object) "DST_CHR_CHANCEBLEEDING",
      (object) "DST_RECOVERY_EXP",
      (object) "DST_ADJDEF_RATE",
      (object) "DST_MP_DEC_RATE",
      (object) "DST_FP_DEC_RATE",
      (object) "DST_SPELL_RATE",
      (object) "DST_CAST_CRITICAL_RATE",
      (object) "DST_CRITICAL_BONUS",
      (object) "DST_SKILL_LEVEL",
      (object) "DST_MONSTER_DMG",
      (object) "DST_PVP_DMG",
      (object) "DST_MELEE_STEALHP",
      (object) "DST_HEAL",
      (object) "DST_ATKPOWER",
      (object) "DST_ONEHANDMASTER_DMG",
      (object) "DST_TWOHANDMASTER_DMG",
      (object) "DST_YOYOMASTER_DMG",
      (object) "DST_BOWMASTER_DMG",
      (object) "DST_KNUCKLEMASTER_DMG",
      (object) "DST_HAWKEYE_RATE",
      (object) "DST_RESIST_MAGIC_RATE",
      (object) "DST_GIFTBOX",
      (object) "DST_RESTPOINT_RATE",
      (object) "DST_IGNORE_DMG_PVP",
      (object) "DST_PVE_DMG_RATE",
      (object) "MAX_ADJPARAMARY",
      (object) "DST_GOLD",
      (object) "DST_PXP",
      (object) "DST_RESIST_ALL",
      (object) "DST_STAT_ALLUP",
      (object) "DST_HPDMG_UP",
      (object) "DST_DEFHITRATE_DOWN",
      (object) "DST_CURECHR",
      (object) "DST_HP_RECOVERY_RATE",
      (object) "DST_MP_RECOVERY_RATE",
      (object) "DST_FP_RECOVERY_RATE",
      (object) "DST_LOCOMOTION",
      (object) "DST_MASTRY_ALL",
      (object) "DST_ALL_RECOVERY",
      (object) "DST_ALL_RECOVERY_RATE",
      (object) "DST_KILL_ALL",
      (object) "DST_KILL_HP_RATE",
      (object) "DST_KILL_MP_RATE",
      (object) "DST_KILL_FP_RATE",
      (object) "DST_KILL_ALL_RATE",
      (object) "DST_ALL_DEC_RATE",
      (object) "DST_FORCE_DAMAGE_MAX_HP_RATE",
      (object) "DST_FORCE_DAMAGE_SAFE_HP_RATE",
      (object) "DST_FORCE_DAMAGE_VALUE",
      (object) "DST_HEAL_HP_RATE",
      (object) "DST_HEAL_MP_RATE",
      (object) "DST_HEAL_FP_RATE",
      (object) "DST_HEAL_HP_VALUE",
      (object) "DST_HEAL_MP_VALUE",
      (object) "DST_HEAL_FP_VALUE"
    });
    ComboBox cbDstEffecT3_1 = this.CB_DST_EFFECT3;
    point1 = new Point(73, 110);
    Point point37 = point1;
    cbDstEffecT3_1.Location = point37;
    this.CB_DST_EFFECT3.Name = "CB_DST_EFFECT3";
    ComboBox cbDstEffecT3_2 = this.CB_DST_EFFECT3;
    size1 = new Size(57, 21);
    Size size48 = size1;
    cbDstEffecT3_2.Size = size48;
    this.CB_DST_EFFECT3.TabIndex = 93;
    this.CB_DST_EFFECT2.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_DST_EFFECT2.DropDownWidth = 200;
    this.CB_DST_EFFECT2.FormattingEnabled = true;
    this.CB_DST_EFFECT2.Items.AddRange(new object[123]
    {
      (object) "None",
      (object) "DST_STR",
      (object) "DST_DEX",
      (object) "DST_INT",
      (object) "DST_STA",
      (object) "DST_YOY_DMG",
      (object) "DST_BOW_DMG",
      (object) "DST_CHR_RANGE",
      (object) "DST_BLOCK_RANGE",
      (object) "DST_CHR_CHANCECRITICAL",
      (object) "DST_CHR_BLEEDING",
      (object) "DST_SPEED",
      (object) "DST_ABILITY_MIN",
      (object) "DST_ABILITY_MAX",
      (object) "DST_BLOCK_MELEE",
      (object) "DST_MASTRY_EARTH",
      (object) "DST_STOP_MOVEMENT",
      (object) "DST_MASTRY_FIRE",
      (object) "DST_MASTRY_WATER",
      (object) "DST_MASTRY_ELECTRICITY",
      (object) "DST_MASTRY_WIND",
      (object) "DST_KNUCKLE_DMG",
      (object) "DST_PVP_DMG_RATE",
      (object) "DST_ATTACKSPEED",
      (object) "DST_SWD_DMG",
      (object) "DST_ADJDEF",
      (object) "DST_RESIST_MAGIC",
      (object) "DST_RESIST_ELECTRICITY",
      (object) "DST_REFLECT_DAMAGE",
      (object) "DST_RESIST_FIRE",
      (object) "DST_RESIST_WIND",
      (object) "DST_RESIST_WATER",
      (object) "DST_RESIST_EARTH",
      (object) "DST_AXE_DMG",
      (object) "DST_HP_MAX",
      (object) "DST_MP_MAX",
      (object) "DST_FP_MAX",
      (object) "DST_HP",
      (object) "DST_MP",
      (object) "DST_FP",
      (object) "DST_HP_RECOVERY",
      (object) "DST_MP_RECOVERY",
      (object) "DST_FP_RECOVERY",
      (object) "DST_KILL_HP",
      (object) "DST_KILL_MP",
      (object) "DST_KILL_FP",
      (object) "DST_ADJ_HITRATE",
      (object) "DST_CLEARBUFF",
      (object) "DST_CHR_STEALHP_IMM",
      (object) "DST_ATTACKSPEED_RATE",
      (object) "DST_HP_MAX_RATE",
      (object) "DST_MP_MAX_RATE",
      (object) "DST_FP_MAX_RATE",
      (object) "DST_CHR_WEAEATKCHANGE",
      (object) "DST_CHR_STEALHP",
      (object) "DST_CHR_CHANCESTUN",
      (object) "DST_AUTOHP",
      (object) "DST_CHR_CHANCEDARK",
      (object) "DST_CHR_CHANCEPOISON",
      (object) "DST_IMMUNITY",
      (object) "DST_ADDMAGIC",
      (object) "DST_CHR_DMG",
      (object) "DST_CHRSTATE",
      (object) "DST_PARRY",
      (object) "DST_ATKPOWER_RATE",
      (object) "DST_EXPERIENCE",
      (object) "DST_JUMPING",
      (object) "DST_CHR_CHANCESTEALHP",
      (object) "DST_CHR_CHANCEBLEEDING",
      (object) "DST_RECOVERY_EXP",
      (object) "DST_ADJDEF_RATE",
      (object) "DST_MP_DEC_RATE",
      (object) "DST_FP_DEC_RATE",
      (object) "DST_SPELL_RATE",
      (object) "DST_CAST_CRITICAL_RATE",
      (object) "DST_CRITICAL_BONUS",
      (object) "DST_SKILL_LEVEL",
      (object) "DST_MONSTER_DMG",
      (object) "DST_PVP_DMG",
      (object) "DST_MELEE_STEALHP",
      (object) "DST_HEAL",
      (object) "DST_ATKPOWER",
      (object) "DST_ONEHANDMASTER_DMG",
      (object) "DST_TWOHANDMASTER_DMG",
      (object) "DST_YOYOMASTER_DMG",
      (object) "DST_BOWMASTER_DMG",
      (object) "DST_KNUCKLEMASTER_DMG",
      (object) "DST_HAWKEYE_RATE",
      (object) "DST_RESIST_MAGIC_RATE",
      (object) "DST_GIFTBOX",
      (object) "DST_RESTPOINT_RATE",
      (object) "DST_IGNORE_DMG_PVP",
      (object) "DST_PVE_DMG_RATE",
      (object) "MAX_ADJPARAMARY",
      (object) "DST_GOLD",
      (object) "DST_PXP",
      (object) "DST_RESIST_ALL",
      (object) "DST_STAT_ALLUP",
      (object) "DST_HPDMG_UP",
      (object) "DST_DEFHITRATE_DOWN",
      (object) "DST_CURECHR",
      (object) "DST_HP_RECOVERY_RATE",
      (object) "DST_MP_RECOVERY_RATE",
      (object) "DST_FP_RECOVERY_RATE",
      (object) "DST_LOCOMOTION",
      (object) "DST_MASTRY_ALL",
      (object) "DST_ALL_RECOVERY",
      (object) "DST_ALL_RECOVERY_RATE",
      (object) "DST_KILL_ALL",
      (object) "DST_KILL_HP_RATE",
      (object) "DST_KILL_MP_RATE",
      (object) "DST_KILL_FP_RATE",
      (object) "DST_KILL_ALL_RATE",
      (object) "DST_ALL_DEC_RATE",
      (object) "DST_FORCE_DAMAGE_MAX_HP_RATE",
      (object) "DST_FORCE_DAMAGE_SAFE_HP_RATE",
      (object) "DST_FORCE_DAMAGE_VALUE",
      (object) "DST_HEAL_HP_RATE",
      (object) "DST_HEAL_MP_RATE",
      (object) "DST_HEAL_FP_RATE",
      (object) "DST_HEAL_HP_VALUE",
      (object) "DST_HEAL_MP_VALUE",
      (object) "DST_HEAL_FP_VALUE"
    });
    ComboBox cbDstEffecT2_1 = this.CB_DST_EFFECT2;
    point1 = new Point(73, 84);
    Point point38 = point1;
    cbDstEffecT2_1.Location = point38;
    this.CB_DST_EFFECT2.Name = "CB_DST_EFFECT2";
    ComboBox cbDstEffecT2_2 = this.CB_DST_EFFECT2;
    size1 = new Size(57, 21);
    Size size49 = size1;
    cbDstEffecT2_2.Size = size49;
    this.CB_DST_EFFECT2.TabIndex = 92;
    this.CB_DST_EFFECT1.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_DST_EFFECT1.DropDownWidth = 200;
    this.CB_DST_EFFECT1.FormattingEnabled = true;
    this.CB_DST_EFFECT1.Items.AddRange(new object[123]
    {
      (object) "None",
      (object) "DST_STR",
      (object) "DST_DEX",
      (object) "DST_INT",
      (object) "DST_STA",
      (object) "DST_YOY_DMG",
      (object) "DST_BOW_DMG",
      (object) "DST_CHR_RANGE",
      (object) "DST_BLOCK_RANGE",
      (object) "DST_CHR_CHANCECRITICAL",
      (object) "DST_CHR_BLEEDING",
      (object) "DST_SPEED",
      (object) "DST_ABILITY_MIN",
      (object) "DST_ABILITY_MAX",
      (object) "DST_BLOCK_MELEE",
      (object) "DST_MASTRY_EARTH",
      (object) "DST_STOP_MOVEMENT",
      (object) "DST_MASTRY_FIRE",
      (object) "DST_MASTRY_WATER",
      (object) "DST_MASTRY_ELECTRICITY",
      (object) "DST_MASTRY_WIND",
      (object) "DST_KNUCKLE_DMG",
      (object) "DST_PVP_DMG_RATE",
      (object) "DST_ATTACKSPEED",
      (object) "DST_SWD_DMG",
      (object) "DST_ADJDEF",
      (object) "DST_RESIST_MAGIC",
      (object) "DST_RESIST_ELECTRICITY",
      (object) "DST_REFLECT_DAMAGE",
      (object) "DST_RESIST_FIRE",
      (object) "DST_RESIST_WIND",
      (object) "DST_RESIST_WATER",
      (object) "DST_RESIST_EARTH",
      (object) "DST_AXE_DMG",
      (object) "DST_HP_MAX",
      (object) "DST_MP_MAX",
      (object) "DST_FP_MAX",
      (object) "DST_HP",
      (object) "DST_MP",
      (object) "DST_FP",
      (object) "DST_HP_RECOVERY",
      (object) "DST_MP_RECOVERY",
      (object) "DST_FP_RECOVERY",
      (object) "DST_KILL_HP",
      (object) "DST_KILL_MP",
      (object) "DST_KILL_FP",
      (object) "DST_ADJ_HITRATE",
      (object) "DST_CLEARBUFF",
      (object) "DST_CHR_STEALHP_IMM",
      (object) "DST_ATTACKSPEED_RATE",
      (object) "DST_HP_MAX_RATE",
      (object) "DST_MP_MAX_RATE",
      (object) "DST_FP_MAX_RATE",
      (object) "DST_CHR_WEAEATKCHANGE",
      (object) "DST_CHR_STEALHP",
      (object) "DST_CHR_CHANCESTUN",
      (object) "DST_AUTOHP",
      (object) "DST_CHR_CHANCEDARK",
      (object) "DST_CHR_CHANCEPOISON",
      (object) "DST_IMMUNITY",
      (object) "DST_ADDMAGIC",
      (object) "DST_CHR_DMG",
      (object) "DST_CHRSTATE",
      (object) "DST_PARRY",
      (object) "DST_ATKPOWER_RATE",
      (object) "DST_EXPERIENCE",
      (object) "DST_JUMPING",
      (object) "DST_CHR_CHANCESTEALHP",
      (object) "DST_CHR_CHANCEBLEEDING",
      (object) "DST_RECOVERY_EXP",
      (object) "DST_ADJDEF_RATE",
      (object) "DST_MP_DEC_RATE",
      (object) "DST_FP_DEC_RATE",
      (object) "DST_SPELL_RATE",
      (object) "DST_CAST_CRITICAL_RATE",
      (object) "DST_CRITICAL_BONUS",
      (object) "DST_SKILL_LEVEL",
      (object) "DST_MONSTER_DMG",
      (object) "DST_PVP_DMG",
      (object) "DST_MELEE_STEALHP",
      (object) "DST_HEAL",
      (object) "DST_ATKPOWER",
      (object) "DST_ONEHANDMASTER_DMG",
      (object) "DST_TWOHANDMASTER_DMG",
      (object) "DST_YOYOMASTER_DMG",
      (object) "DST_BOWMASTER_DMG",
      (object) "DST_KNUCKLEMASTER_DMG",
      (object) "DST_HAWKEYE_RATE",
      (object) "DST_RESIST_MAGIC_RATE",
      (object) "DST_GIFTBOX",
      (object) "DST_RESTPOINT_RATE",
      (object) "DST_IGNORE_DMG_PVP",
      (object) "DST_PVE_DMG_RATE",
      (object) "MAX_ADJPARAMARY",
      (object) "DST_GOLD",
      (object) "DST_PXP",
      (object) "DST_RESIST_ALL",
      (object) "DST_STAT_ALLUP",
      (object) "DST_HPDMG_UP",
      (object) "DST_DEFHITRATE_DOWN",
      (object) "DST_CURECHR",
      (object) "DST_HP_RECOVERY_RATE",
      (object) "DST_MP_RECOVERY_RATE",
      (object) "DST_FP_RECOVERY_RATE",
      (object) "DST_LOCOMOTION",
      (object) "DST_MASTRY_ALL",
      (object) "DST_ALL_RECOVERY",
      (object) "DST_ALL_RECOVERY_RATE",
      (object) "DST_KILL_ALL",
      (object) "DST_KILL_HP_RATE",
      (object) "DST_KILL_MP_RATE",
      (object) "DST_KILL_FP_RATE",
      (object) "DST_KILL_ALL_RATE",
      (object) "DST_ALL_DEC_RATE",
      (object) "DST_FORCE_DAMAGE_MAX_HP_RATE",
      (object) "DST_FORCE_DAMAGE_SAFE_HP_RATE",
      (object) "DST_FORCE_DAMAGE_VALUE",
      (object) "DST_HEAL_HP_RATE",
      (object) "DST_HEAL_MP_RATE",
      (object) "DST_HEAL_FP_RATE",
      (object) "DST_HEAL_HP_VALUE",
      (object) "DST_HEAL_MP_VALUE",
      (object) "DST_HEAL_FP_VALUE"
    });
    ComboBox cbDstEffecT1_1 = this.CB_DST_EFFECT1;
    point1 = new Point(73, 58);
    Point point39 = point1;
    cbDstEffecT1_1.Location = point39;
    this.CB_DST_EFFECT1.Name = "CB_DST_EFFECT1";
    ComboBox cbDstEffecT1_2 = this.CB_DST_EFFECT1;
    size1 = new Size(57, 21);
    Size size50 = size1;
    cbDstEffecT1_2.Size = size50;
    this.CB_DST_EFFECT1.TabIndex = 91;
    NumericUpDown nudDstValuE3_1 = this.NUD_DST_VALUE3;
    point1 = new Point(189, 110);
    Point point40 = point1;
    nudDstValuE3_1.Location = point40;
    NumericUpDown nudDstValuE3_2 = this.NUD_DST_VALUE3;
    num1 = new Decimal(new int[4]{ 999, 0, 0, 0 });
    Decimal num8 = num1;
    nudDstValuE3_2.Maximum = num8;
    this.NUD_DST_VALUE3.Name = "NUD_DST_VALUE3";
    NumericUpDown nudDstValuE3_3 = this.NUD_DST_VALUE3;
    size1 = new Size(44, 20);
    Size size51 = size1;
    nudDstValuE3_3.Size = size51;
    this.NUD_DST_VALUE3.TabIndex = 90;
    this.NUD_DST_VALUE3.TextAlign = HorizontalAlignment.Center;
    this.NUD_DST_VALUE3.ThousandsSeparator = true;
    NumericUpDown nudDstValuE2_1 = this.NUD_DST_VALUE2;
    point1 = new Point(189, 84);
    Point point41 = point1;
    nudDstValuE2_1.Location = point41;
    NumericUpDown nudDstValuE2_2 = this.NUD_DST_VALUE2;
    num1 = new Decimal(new int[4]{ 999, 0, 0, 0 });
    Decimal num9 = num1;
    nudDstValuE2_2.Maximum = num9;
    this.NUD_DST_VALUE2.Name = "NUD_DST_VALUE2";
    NumericUpDown nudDstValuE2_3 = this.NUD_DST_VALUE2;
    size1 = new Size(44, 20);
    Size size52 = size1;
    nudDstValuE2_3.Size = size52;
    this.NUD_DST_VALUE2.TabIndex = 89;
    this.NUD_DST_VALUE2.TextAlign = HorizontalAlignment.Center;
    this.NUD_DST_VALUE2.ThousandsSeparator = true;
    NumericUpDown nudDstValuE1_1 = this.NUD_DST_VALUE1;
    point1 = new Point(189, 58);
    Point point42 = point1;
    nudDstValuE1_1.Location = point42;
    NumericUpDown nudDstValuE1_2 = this.NUD_DST_VALUE1;
    num1 = new Decimal(new int[4]{ 999, 0, 0, 0 });
    Decimal num10 = num1;
    nudDstValuE1_2.Maximum = num10;
    this.NUD_DST_VALUE1.Name = "NUD_DST_VALUE1";
    NumericUpDown nudDstValuE1_3 = this.NUD_DST_VALUE1;
    size1 = new Size(44, 20);
    Size size53 = size1;
    nudDstValuE1_3.Size = size53;
    this.NUD_DST_VALUE1.TabIndex = 88;
    this.NUD_DST_VALUE1.TextAlign = HorizontalAlignment.Center;
    this.NUD_DST_VALUE1.ThousandsSeparator = true;
    this.CB_HANDED.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_HANDED.DropDownWidth = 100;
    this.CB_HANDED.FormattingEnabled = true;
    this.CB_HANDED.Items.AddRange(new object[3]
    {
      (object) "None",
      (object) "One",
      (object) "Two"
    });
    ComboBox cbHanded1 = this.CB_HANDED;
    point1 = new Point(189, 32 /*0x20*/);
    Point point43 = point1;
    cbHanded1.Location = point43;
    this.CB_HANDED.Name = "CB_HANDED";
    ComboBox cbHanded2 = this.CB_HANDED;
    size1 = new Size(44, 21);
    Size size54 = size1;
    cbHanded2.Size = size54;
    this.CB_HANDED.TabIndex = 87;
    NumericUpDown nudAtkMax1 = this.NUD_ATK_MAX;
    point1 = new Point(163, 6);
    Point point44 = point1;
    nudAtkMax1.Location = point44;
    NumericUpDown nudAtkMax2 = this.NUD_ATK_MAX;
    num1 = new Decimal(new int[4]{ 9999999, 0, 0, 0 });
    Decimal num11 = num1;
    nudAtkMax2.Maximum = num11;
    this.NUD_ATK_MAX.Name = "NUD_ATK_MAX";
    NumericUpDown nudAtkMax3 = this.NUD_ATK_MAX;
    size1 = new Size(71, 20);
    Size size55 = size1;
    nudAtkMax3.Size = size55;
    this.NUD_ATK_MAX.TabIndex = 86;
    this.NUD_ATK_MAX.TextAlign = HorizontalAlignment.Center;
    this.NUD_ATK_MAX.ThousandsSeparator = true;
    NumericUpDown nudAtkMin1 = this.NUD_ATK_MIN;
    point1 = new Point(73, 6);
    Point point45 = point1;
    nudAtkMin1.Location = point45;
    NumericUpDown nudAtkMin2 = this.NUD_ATK_MIN;
    num1 = new Decimal(new int[4]{ 9999999, 0, 0, 0 });
    Decimal num12 = num1;
    nudAtkMin2.Maximum = num12;
    this.NUD_ATK_MIN.Name = "NUD_ATK_MIN";
    NumericUpDown nudAtkMin3 = this.NUD_ATK_MIN;
    size1 = new Size(71, 20);
    Size size56 = size1;
    nudAtkMin3.Size = size56;
    this.NUD_ATK_MIN.TabIndex = 85;
    this.NUD_ATK_MIN.TextAlign = HorizontalAlignment.Center;
    this.NUD_ATK_MIN.ThousandsSeparator = true;
    this.CB_ATKSPEED.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_ATKSPEED.DropDownWidth = 100;
    this.CB_ATKSPEED.FormattingEnabled = true;
    this.CB_ATKSPEED.Items.AddRange(new object[6]
    {
      (object) "None",
      (object) "Very slow",
      (object) "Slow",
      (object) "Normal",
      (object) "Fast",
      (object) "Very fast"
    });
    ComboBox cbAtkspeed1 = this.CB_ATKSPEED;
    point1 = new Point(73, 32 /*0x20*/);
    Point point46 = point1;
    cbAtkspeed1.Location = point46;
    this.CB_ATKSPEED.Name = "CB_ATKSPEED";
    ComboBox cbAtkspeed2 = this.CB_ATKSPEED;
    size1 = new Size(57, 21);
    Size size57 = size1;
    cbAtkspeed2.Size = size57;
    this.CB_ATKSPEED.TabIndex = 81;
    this.Label21.AutoSize = true;
    Label label21_1 = this.Label21;
    point1 = new Point(136, 113);
    Point point47 = point1;
    label21_1.Location = point47;
    this.Label21.Name = "Label21";
    Label label21_2 = this.Label21;
    size1 = new Size(46, 13);
    Size size58 = size1;
    label21_2.Size = size58;
    this.Label21.TabIndex = 48 /*0x30*/;
    this.Label21.Text = "Value 3:";
    this.Label22.AutoSize = true;
    Label label22_1 = this.Label22;
    point1 = new Point(8, 113);
    Point point48 = point1;
    label22_1.Location = point48;
    this.Label22.Name = "Label22";
    Label label22_2 = this.Label22;
    size1 = new Size(47, 13);
    Size size59 = size1;
    label22_2.Size = size59;
    this.Label22.TabIndex = 46;
    this.Label22.Text = "Effect 3:";
    this.Label19.AutoSize = true;
    Label label19_1 = this.Label19;
    point1 = new Point(136, 87);
    Point point49 = point1;
    label19_1.Location = point49;
    this.Label19.Name = "Label19";
    Label label19_2 = this.Label19;
    size1 = new Size(46, 13);
    Size size60 = size1;
    label19_2.Size = size60;
    this.Label19.TabIndex = 44;
    this.Label19.Text = "Value 2:";
    this.Label20.AutoSize = true;
    Label label20_1 = this.Label20;
    point1 = new Point(8, 87);
    Point point50 = point1;
    label20_1.Location = point50;
    this.Label20.Name = "Label20";
    Label label20_2 = this.Label20;
    size1 = new Size(47, 13);
    Size size61 = size1;
    label20_2.Size = size61;
    this.Label20.TabIndex = 42;
    this.Label20.Text = "Effect 2:";
    this.Label18.AutoSize = true;
    Label label18_1 = this.Label18;
    point1 = new Point(136, 61);
    Point point51 = point1;
    label18_1.Location = point51;
    this.Label18.Name = "Label18";
    Label label18_2 = this.Label18;
    size1 = new Size(46, 13);
    Size size62 = size1;
    label18_2.Size = size62;
    this.Label18.TabIndex = 40;
    this.Label18.Text = "Value 1:";
    this.Label17.AutoSize = true;
    Label label17_1 = this.Label17;
    point1 = new Point(8, 61);
    Point point52 = point1;
    label17_1.Location = point52;
    this.Label17.Name = "Label17";
    Label label17_2 = this.Label17;
    size1 = new Size(47, 13);
    Size size63 = size1;
    label17_2.Size = size63;
    this.Label17.TabIndex = 38;
    this.Label17.Text = "Effect 1:";
    this.Label15.AutoSize = true;
    Label label15_1 = this.Label15;
    point1 = new Point(136, 35);
    Point point53 = point1;
    label15_1.Location = point53;
    this.Label15.Name = "Label15";
    Label label15_2 = this.Label15;
    size1 = new Size(48 /*0x30*/, 13);
    Size size64 = size1;
    label15_2.Size = size64;
    this.Label15.TabIndex = 36;
    this.Label15.Text = "Handed:";
    this.Label14.AutoSize = true;
    Label label14_1 = this.Label14;
    point1 = new Point(8, 35);
    Point point54 = point1;
    label14_1.Location = point54;
    this.Label14.Name = "Label14";
    Label label14_2 = this.Label14;
    size1 = new Size(65, 13);
    Size size65 = size1;
    label14_2.Size = size65;
    this.Label14.TabIndex = 34;
    this.Label14.Text = "ATK Speed:";
    this.Label5.AutoSize = true;
    Label label5_1 = this.Label5;
    point1 = new Point(8, 9);
    Point point55 = point1;
    label5_1.Location = point55;
    this.Label5.Name = "Label5";
    Label label5_2 = this.Label5;
    size1 = new Size(57, 13);
    Size size66 = size1;
    label5_2.Size = size66;
    this.Label5.TabIndex = 13;
    this.Label5.Text = "ATK/DEF:";
    this.Label6.AutoSize = true;
    Label label6_1 = this.Label6;
    point1 = new Point(146, 9);
    Point point56 = point1;
    label6_1.Location = point56;
    this.Label6.Name = "Label6";
    Label label6_2 = this.Label6;
    size1 = new Size(14, 13);
    Size size67 = size1;
    label6_2.Size = size67;
    this.Label6.TabIndex = 14;
    this.Label6.Text = "~";
    this.TabPage3.Controls.Add((Control) this.GroupBox2);
    this.TabPage3.Controls.Add((Control) this.GroupBox1);
    TabPage tabPage3_1 = this.TabPage3;
    point1 = new Point(4, 22);
    Point point57 = point1;
    tabPage3_1.Location = point57;
    this.TabPage3.Name = "TabPage3";
    TabPage tabPage3_2 = this.TabPage3;
    padding1 = new Padding(3);
    Padding padding4 = padding1;
    tabPage3_2.Padding = padding4;
    TabPage tabPage3_3 = this.TabPage3;
    size1 = new Size(247, 242);
    Size size68 = size1;
    tabPage3_3.Size = size68;
    this.TabPage3.TabIndex = 2;
    this.TabPage3.Text = "Blinkwing / Ticket";
    this.TabPage3.UseVisualStyleBackColor = true;
    this.GroupBox2.Controls.Add((Control) this.TB_TICKET_X);
    this.GroupBox2.Controls.Add((Control) this.Label29);
    this.GroupBox2.Controls.Add((Control) this.Label28);
    this.GroupBox2.Controls.Add((Control) this.TB_TICKET_Y);
    this.GroupBox2.Controls.Add((Control) this.Label27);
    this.GroupBox2.Controls.Add((Control) this.TB_TICKET_Z);
    this.GroupBox2.Controls.Add((Control) this.TB_TICKET_ID);
    this.GroupBox2.Controls.Add((Control) this.TB_TICKET_DURABILITY);
    GroupBox groupBox2_1 = this.GroupBox2;
    point1 = new Point(11, 120);
    Point point58 = point1;
    groupBox2_1.Location = point58;
    this.GroupBox2.Name = "GroupBox2";
    GroupBox groupBox2_2 = this.GroupBox2;
    size1 = new Size(228, 90);
    Size size69 = size1;
    groupBox2_2.Size = size69;
    this.GroupBox2.TabIndex = 43;
    this.GroupBox2.TabStop = false;
    this.GroupBox2.Text = "Ticket";
    TextBox tbTicketX1 = this.TB_TICKET_X;
    point1 = new Point(71, 46);
    Point point59 = point1;
    tbTicketX1.Location = point59;
    this.TB_TICKET_X.Name = "TB_TICKET_X";
    TextBox tbTicketX2 = this.TB_TICKET_X;
    size1 = new Size(44, 20);
    Size size70 = size1;
    tbTicketX2.Size = size70;
    this.TB_TICKET_X.TabIndex = 42;
    this.TB_TICKET_X.TextAlign = HorizontalAlignment.Center;
    this.Label29.AutoSize = true;
    Label label29_1 = this.Label29;
    point1 = new Point(6, 49);
    Point point60 = point1;
    label29_1.Location = point60;
    this.Label29.Name = "Label29";
    Label label29_2 = this.Label29;
    size1 = new Size(66, 13);
    Size size71 = size1;
    label29_2.Size = size71;
    this.Label29.TabIndex = 43;
    this.Label29.Text = "Coordinates:";
    this.Label28.AutoSize = true;
    Label label28_1 = this.Label28;
    point1 = new Point(6, 23);
    Point point61 = point1;
    label28_1.Location = point61;
    this.Label28.Name = "Label28";
    Label label28_2 = this.Label28;
    size1 = new Size(45, 13);
    Size size72 = size1;
    label28_2.Size = size72;
    this.Label28.TabIndex = 42;
    this.Label28.Text = "Map ID:";
    TextBox tbTicketY1 = this.TB_TICKET_Y;
    point1 = new Point(121, 46);
    Point point62 = point1;
    tbTicketY1.Location = point62;
    this.TB_TICKET_Y.Name = "TB_TICKET_Y";
    TextBox tbTicketY2 = this.TB_TICKET_Y;
    size1 = new Size(44, 20);
    Size size73 = size1;
    tbTicketY2.Size = size73;
    this.TB_TICKET_Y.TabIndex = 44;
    this.TB_TICKET_Y.TextAlign = HorizontalAlignment.Center;
    this.Label27.AutoSize = true;
    Label label27_1 = this.Label27;
    point1 = new Point(118, 23);
    Point point63 = point1;
    label27_1.Location = point63;
    this.Label27.Name = "Label27";
    Label label27_2 = this.Label27;
    size1 = new Size(53, 13);
    Size size74 = size1;
    label27_2.Size = size74;
    this.Label27.TabIndex = 42;
    this.Label27.Text = "Durability:";
    TextBox tbTicketZ1 = this.TB_TICKET_Z;
    point1 = new Point(171, 46);
    Point point64 = point1;
    tbTicketZ1.Location = point64;
    this.TB_TICKET_Z.Name = "TB_TICKET_Z";
    TextBox tbTicketZ2 = this.TB_TICKET_Z;
    size1 = new Size(44, 20);
    Size size75 = size1;
    tbTicketZ2.Size = size75;
    this.TB_TICKET_Z.TabIndex = 45;
    this.TB_TICKET_Z.TextAlign = HorizontalAlignment.Center;
    TextBox tbTicketId1 = this.TB_TICKET_ID;
    point1 = new Point(71, 20);
    Point point65 = point1;
    tbTicketId1.Location = point65;
    this.TB_TICKET_ID.Name = "TB_TICKET_ID";
    TextBox tbTicketId2 = this.TB_TICKET_ID;
    size1 = new Size(44, 20);
    Size size76 = size1;
    tbTicketId2.Size = size76;
    this.TB_TICKET_ID.TabIndex = 43;
    this.TB_TICKET_ID.TextAlign = HorizontalAlignment.Center;
    TextBox ticketDurability1 = this.TB_TICKET_DURABILITY;
    point1 = new Point(171, 20);
    Point point66 = point1;
    ticketDurability1.Location = point66;
    this.TB_TICKET_DURABILITY.Name = "TB_TICKET_DURABILITY";
    TextBox ticketDurability2 = this.TB_TICKET_DURABILITY;
    size1 = new Size(44, 20);
    Size size77 = size1;
    ticketDurability2.Size = size77;
    this.TB_TICKET_DURABILITY.TabIndex = 42;
    this.TB_TICKET_DURABILITY.TextAlign = HorizontalAlignment.Center;
    this.GroupBox1.Controls.Add((Control) this.Label23);
    this.GroupBox1.Controls.Add((Control) this.Label26);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_ID);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_KEYWORD);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_X);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_READY);
    this.GroupBox1.Controls.Add((Control) this.Label24);
    this.GroupBox1.Controls.Add((Control) this.Label25);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_Y);
    this.GroupBox1.Controls.Add((Control) this.TB_BLINKWING_Z);
    GroupBox groupBox1_1 = this.GroupBox1;
    point1 = new Point(11, 6);
    Point point67 = point1;
    groupBox1_1.Location = point67;
    this.GroupBox1.Name = "GroupBox1";
    GroupBox groupBox1_2 = this.GroupBox1;
    size1 = new Size(228, 108);
    Size size78 = size1;
    groupBox1_2.Size = size78;
    this.GroupBox1.TabIndex = 42;
    this.GroupBox1.TabStop = false;
    this.GroupBox1.Text = "Blinkwing";
    this.Label23.AutoSize = true;
    Label label23_1 = this.Label23;
    point1 = new Point(6, 23);
    Point point68 = point1;
    label23_1.Location = point68;
    this.Label23.Name = "Label23";
    Label label23_2 = this.Label23;
    size1 = new Size(45, 13);
    Size size79 = size1;
    label23_2.Size = size79;
    this.Label23.TabIndex = 4;
    this.Label23.Text = "Map ID:";
    this.Label26.AutoSize = true;
    Label label26_1 = this.Label26;
    point1 = new Point(6, 75);
    Point point69 = point1;
    label26_1.Location = point69;
    this.Label26.Name = "Label26";
    Label label26_2 = this.Label26;
    size1 = new Size(51, 13);
    Size size80 = size1;
    label26_2.Size = size80;
    this.Label26.TabIndex = 41;
    this.Label26.Text = "Keyword:";
    TextBox tbBlinkwingId1 = this.TB_BLINKWING_ID;
    point1 = new Point(71, 20);
    Point point70 = point1;
    tbBlinkwingId1.Location = point70;
    this.TB_BLINKWING_ID.Name = "TB_BLINKWING_ID";
    TextBox tbBlinkwingId2 = this.TB_BLINKWING_ID;
    size1 = new Size(44, 20);
    Size size81 = size1;
    tbBlinkwingId2.Size = size81;
    this.TB_BLINKWING_ID.TabIndex = 5;
    this.TB_BLINKWING_ID.TextAlign = HorizontalAlignment.Center;
    TextBox blinkwingKeyword1 = this.TB_BLINKWING_KEYWORD;
    point1 = new Point(71, 72);
    Point point71 = point1;
    blinkwingKeyword1.Location = point71;
    this.TB_BLINKWING_KEYWORD.Name = "TB_BLINKWING_KEYWORD";
    TextBox blinkwingKeyword2 = this.TB_BLINKWING_KEYWORD;
    size1 = new Size(144 /*0x90*/, 20);
    Size size82 = size1;
    blinkwingKeyword2.Size = size82;
    this.TB_BLINKWING_KEYWORD.TabIndex = 40;
    this.TB_BLINKWING_KEYWORD.TextAlign = HorizontalAlignment.Center;
    TextBox tbBlinkwingX1 = this.TB_BLINKWING_X;
    point1 = new Point(71, 46);
    Point point72 = point1;
    tbBlinkwingX1.Location = point72;
    this.TB_BLINKWING_X.Name = "TB_BLINKWING_X";
    TextBox tbBlinkwingX2 = this.TB_BLINKWING_X;
    size1 = new Size(44, 20);
    Size size83 = size1;
    tbBlinkwingX2.Size = size83;
    this.TB_BLINKWING_X.TabIndex = 34;
    this.TB_BLINKWING_X.TextAlign = HorizontalAlignment.Center;
    TextBox tbBlinkwingReady1 = this.TB_BLINKWING_READY;
    point1 = new Point(171, 20);
    Point point73 = point1;
    tbBlinkwingReady1.Location = point73;
    this.TB_BLINKWING_READY.Name = "TB_BLINKWING_READY";
    TextBox tbBlinkwingReady2 = this.TB_BLINKWING_READY;
    size1 = new Size(44, 20);
    Size size84 = size1;
    tbBlinkwingReady2.Size = size84;
    this.TB_BLINKWING_READY.TabIndex = 39;
    this.TB_BLINKWING_READY.TextAlign = HorizontalAlignment.Center;
    this.Label24.AutoSize = true;
    Label label24_1 = this.Label24;
    point1 = new Point(6, 49);
    Point point74 = point1;
    label24_1.Location = point74;
    this.Label24.Name = "Label24";
    Label label24_2 = this.Label24;
    size1 = new Size(66, 13);
    Size size85 = size1;
    label24_2.Size = size85;
    this.Label24.TabIndex = 35;
    this.Label24.Text = "Coordinates:";
    this.Label25.AutoSize = true;
    Label label25_1 = this.Label25;
    point1 = new Point(121, 23);
    Point point75 = point1;
    label25_1.Location = point75;
    this.Label25.Name = "Label25";
    Label label25_2 = this.Label25;
    size1 = new Size(41, 13);
    Size size86 = size1;
    label25_2.Size = size86;
    this.Label25.TabIndex = 38;
    this.Label25.Text = "Ready:";
    TextBox tbBlinkwingY1 = this.TB_BLINKWING_Y;
    point1 = new Point(121, 46);
    Point point76 = point1;
    tbBlinkwingY1.Location = point76;
    this.TB_BLINKWING_Y.Name = "TB_BLINKWING_Y";
    TextBox tbBlinkwingY2 = this.TB_BLINKWING_Y;
    size1 = new Size(44, 20);
    Size size87 = size1;
    tbBlinkwingY2.Size = size87;
    this.TB_BLINKWING_Y.TabIndex = 36;
    this.TB_BLINKWING_Y.TextAlign = HorizontalAlignment.Center;
    TextBox tbBlinkwingZ1 = this.TB_BLINKWING_Z;
    point1 = new Point(171, 46);
    Point point77 = point1;
    tbBlinkwingZ1.Location = point77;
    this.TB_BLINKWING_Z.Name = "TB_BLINKWING_Z";
    TextBox tbBlinkwingZ2 = this.TB_BLINKWING_Z;
    size1 = new Size(44, 20);
    Size size88 = size1;
    tbBlinkwingZ2.Size = size88;
    this.TB_BLINKWING_Z.TabIndex = 37;
    this.TB_BLINKWING_Z.TextAlign = HorizontalAlignment.Center;
    this.Panel3.Controls.Add((Control) this.Button2);
    this.Panel3.Controls.Add((Control) this.Button1);
    this.Panel3.Dock = DockStyle.Bottom;
    Panel panel3_1 = this.Panel3;
    point1 = new Point(0, 268);
    Point point78 = point1;
    panel3_1.Location = point78;
    this.Panel3.Name = "Panel3";
    Panel panel3_2 = this.Panel3;
    size1 = new Size((int) byte.MaxValue, 41);
    Size size89 = size1;
    panel3_2.Size = size89;
    this.Panel3.TabIndex = 36;
    this.Button2.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    Button button2_1 = this.Button2;
    point1 = new Point(131, 5);
    Point point79 = point1;
    button2_1.Location = point79;
    this.Button2.Name = "Button2";
    Button button2_2 = this.Button2;
    size1 = new Size(106, 32 /*0x20*/);
    Size size90 = size1;
    button2_2.Size = size90;
    this.Button2.TabIndex = 1;
    this.Button2.Text = "Reset";
    this.Button2.UseVisualStyleBackColor = true;
    this.Button1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    Button button1_1 = this.Button1;
    point1 = new Point(19, 5);
    Point point80 = point1;
    button1_1.Location = point80;
    this.Button1.Name = "Button1";
    Button button1_2 = this.Button1;
    size1 = new Size(106, 32 /*0x20*/);
    Size size91 = size1;
    button1_2.Size = size91;
    this.Button1.TabIndex = 0;
    this.Button1.Text = "Save";
    this.Button1.UseVisualStyleBackColor = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    size1 = new Size(455, 356);
    this.ClientSize = size1;
    this.Controls.Add((Control) this.Panel2);
    this.Controls.Add((Control) this.Panel1);
    this.Controls.Add((Control) this.ToolStrip1);
    this.Controls.Add((Control) this.StatusStrip1);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.MaximizeBox = false;
    this.Name = nameof (ItemEditor);
    this.Text = "Ruby - Item Editor";
    this.StatusStrip1.ResumeLayout(false);
    this.StatusStrip1.PerformLayout();
    this.ToolStrip1.ResumeLayout(false);
    this.ToolStrip1.PerformLayout();
    this.Panel1.ResumeLayout(false);
    this.Panel2.ResumeLayout(false);
    this.Panel4.ResumeLayout(false);
    this.TabControl1.ResumeLayout(false);
    this.TabPage1.ResumeLayout(false);
    this.TabPage1.PerformLayout();
    this.NUD_RARITY.EndInit();
    this.NUD_MAXPACK.EndInit();
    this.NUD_LEVEL.EndInit();
    this.NUD_PRICE.EndInit();
    this.TabPage2.ResumeLayout(false);
    this.TabPage2.PerformLayout();
    this.NUD_DST_VALUE3.EndInit();
    this.NUD_DST_VALUE2.EndInit();
    this.NUD_DST_VALUE1.EndInit();
    this.NUD_ATK_MAX.EndInit();
    this.NUD_ATK_MIN.EndInit();
    this.TabPage3.ResumeLayout(false);
    this.GroupBox2.ResumeLayout(false);
    this.GroupBox2.PerformLayout();
    this.GroupBox1.ResumeLayout(false);
    this.GroupBox1.PerformLayout();
    this.Panel3.ResumeLayout(false);
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  internal virtual StatusStrip StatusStrip1
  {
    get => this._StatusStrip1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._StatusStrip1 = value;
  }

  internal virtual ToolStrip ToolStrip1
  {
    get => this._ToolStrip1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStrip1 = value;
  }

  internal virtual Panel Panel1
  {
    get => this._Panel1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Panel1 = value;
  }

  internal virtual ListView ListView1
  {
    get => this._ListView1;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler1 = new EventHandler(this.ListView1_SelectedIndexChanged);
      EventHandler eventHandler2 = new EventHandler(this.ListView1_Click);
      ColumnWidthChangingEventHandler changingEventHandler = new ColumnWidthChangingEventHandler(this.ListView1_ColumnWidthChanging);
      if (this._ListView1 != null)
      {
        this._ListView1.SelectedIndexChanged -= eventHandler1;
        this._ListView1.Click -= eventHandler2;
        this._ListView1.ColumnWidthChanging -= changingEventHandler;
      }
      this._ListView1 = value;
      if (this._ListView1 == null)
        return;
      this._ListView1.SelectedIndexChanged += eventHandler1;
      this._ListView1.Click += eventHandler2;
      this._ListView1.ColumnWidthChanging += changingEventHandler;
    }
  }

  internal virtual ColumnHeader ColumnHeader1
  {
    get => this._ColumnHeader1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ColumnHeader1 = value;
  }

  internal virtual Label Label1
  {
    get => this._Label1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label1 = value;
  }

  internal virtual TextBox TB_ID
  {
    get => this._TB_ID;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_ID = value;
  }

  internal virtual TextBox TB_Name
  {
    get => this._TB_Name;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_Name = value;
  }

  internal virtual Label Label2
  {
    get => this._Label2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label2 = value;
  }

  internal virtual Panel Panel2
  {
    get => this._Panel2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Panel2 = value;
  }

  internal virtual Label Label4
  {
    get => this._Label4;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label4 = value;
  }

  internal virtual TextBox TB_Description
  {
    get => this._TB_Description;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_Description = value;
  }

  internal virtual Label Label3
  {
    get => this._Label3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label3 = value;
  }

  internal virtual Label Label6
  {
    get => this._Label6;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label6 = value;
  }

  internal virtual Label Label5
  {
    get => this._Label5;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label5 = value;
  }

  internal virtual Label Label8
  {
    get => this._Label8;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label8 = value;
  }

  internal virtual Label Label7
  {
    get => this._Label7;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label7 = value;
  }

  internal virtual Label Label9
  {
    get => this._Label9;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label9 = value;
  }

  internal virtual Label Label10
  {
    get => this._Label10;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label10 = value;
  }

  internal virtual Label Label11
  {
    get => this._Label11;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label11 = value;
  }

  internal virtual Label Label12
  {
    get => this._Label12;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label12 = value;
  }

  internal virtual Label Label14
  {
    get => this._Label14;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label14 = value;
  }

  internal virtual Label Label13
  {
    get => this._Label13;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label13 = value;
  }

  internal virtual Panel Panel3
  {
    get => this._Panel3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Panel3 = value;
  }

  internal virtual TabControl TabControl1
  {
    get => this._TabControl1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TabControl1 = value;
  }

  internal virtual TabPage TabPage1
  {
    get => this._TabPage1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TabPage1 = value;
  }

  internal virtual TabPage TabPage2
  {
    get => this._TabPage2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TabPage2 = value;
  }

  internal virtual Panel Panel4
  {
    get => this._Panel4;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Panel4 = value;
  }

  internal virtual Label Label15
  {
    get => this._Label15;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label15 = value;
  }

  internal virtual Label Label16
  {
    get => this._Label16;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label16 = value;
  }

  internal virtual TextBox TB_ICON
  {
    get => this._TB_ICON;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_ICON = value;
  }

  internal virtual Label Label21
  {
    get => this._Label21;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label21 = value;
  }

  internal virtual Label Label22
  {
    get => this._Label22;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label22 = value;
  }

  internal virtual Label Label19
  {
    get => this._Label19;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label19 = value;
  }

  internal virtual Label Label20
  {
    get => this._Label20;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label20 = value;
  }

  internal virtual Label Label18
  {
    get => this._Label18;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label18 = value;
  }

  internal virtual Label Label17
  {
    get => this._Label17;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label17 = value;
  }

  internal virtual TabPage TabPage3
  {
    get => this._TabPage3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TabPage3 = value;
  }

  internal virtual TextBox TB_BLINKWING_ID
  {
    get => this._TB_BLINKWING_ID;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_ID = value;
  }

  internal virtual Label Label23
  {
    get => this._Label23;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label23 = value;
  }

  internal virtual TextBox TB_BLINKWING_Z
  {
    get => this._TB_BLINKWING_Z;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_Z = value;
  }

  internal virtual TextBox TB_BLINKWING_Y
  {
    get => this._TB_BLINKWING_Y;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_Y = value;
  }

  internal virtual Label Label24
  {
    get => this._Label24;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label24 = value;
  }

  internal virtual TextBox TB_BLINKWING_X
  {
    get => this._TB_BLINKWING_X;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_X = value;
  }

  internal virtual Label Label25
  {
    get => this._Label25;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label25 = value;
  }

  internal virtual TextBox TB_BLINKWING_READY
  {
    get => this._TB_BLINKWING_READY;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_READY = value;
  }

  internal virtual Label Label26
  {
    get => this._Label26;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label26 = value;
  }

  internal virtual TextBox TB_BLINKWING_KEYWORD
  {
    get => this._TB_BLINKWING_KEYWORD;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_BLINKWING_KEYWORD = value;
  }

  internal virtual GroupBox GroupBox2
  {
    get => this._GroupBox2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._GroupBox2 = value;
  }

  internal virtual Label Label27
  {
    get => this._Label27;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label27 = value;
  }

  internal virtual TextBox TB_TICKET_DURABILITY
  {
    get => this._TB_TICKET_DURABILITY;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_TICKET_DURABILITY = value;
  }

  internal virtual GroupBox GroupBox1
  {
    get => this._GroupBox1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._GroupBox1 = value;
  }

  internal virtual TextBox TB_TICKET_X
  {
    get => this._TB_TICKET_X;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_TICKET_X = value;
  }

  internal virtual Label Label29
  {
    get => this._Label29;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label29 = value;
  }

  internal virtual Label Label28
  {
    get => this._Label28;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label28 = value;
  }

  internal virtual TextBox TB_TICKET_Y
  {
    get => this._TB_TICKET_Y;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_TICKET_Y = value;
  }

  internal virtual TextBox TB_TICKET_Z
  {
    get => this._TB_TICKET_Z;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_TICKET_Z = value;
  }

  internal virtual TextBox TB_TICKET_ID
  {
    get => this._TB_TICKET_ID;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_TICKET_ID = value;
  }

  internal virtual Label Label30
  {
    get => this._Label30;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label30 = value;
  }

  internal virtual TextBox TB_MODEL
  {
    get => this._TB_MODEL;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_MODEL = value;
  }

  internal virtual ComboBox CB_JOB
  {
    get => this._CB_JOB;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_JOB = value;
  }

  internal virtual ComboBox CB_GENDER
  {
    get => this._CB_GENDER;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_GENDER = value;
  }

  internal virtual NumericUpDown NUD_PRICE
  {
    get => this._NUD_PRICE;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_PRICE = value;
  }

  internal virtual ComboBox CB_SHOPABLE
  {
    get => this._CB_SHOPABLE;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_SHOPABLE = value;
  }

  internal virtual NumericUpDown NUD_LEVEL
  {
    get => this._NUD_LEVEL;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_LEVEL = value;
  }

  internal virtual NumericUpDown NUD_MAXPACK
  {
    get => this._NUD_MAXPACK;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_MAXPACK = value;
  }

  internal virtual Button Button2
  {
    get => this._Button2;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Button2_Click);
      if (this._Button2 != null)
        this._Button2.Click -= eventHandler;
      this._Button2 = value;
      if (this._Button2 == null)
        return;
      this._Button2.Click += eventHandler;
    }
  }

  internal virtual Button Button1
  {
    get => this._Button1;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Button1_Click);
      if (this._Button1 != null)
        this._Button1.Click -= eventHandler;
      this._Button1 = value;
      if (this._Button1 == null)
        return;
      this._Button1.Click += eventHandler;
    }
  }

  internal virtual ToolStripStatusLabel ToolStripStatusLabel1
  {
    get => this._ToolStripStatusLabel1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStripStatusLabel1 = value;
  }

  internal virtual ToolStripDropDownButton ToolStripDropDownButton1
  {
    get => this._ToolStripDropDownButton1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStripDropDownButton1 = value;
  }

  internal virtual ToolStripMenuItem SaveToolStripMenuItem
  {
    get => this._SaveToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SaveToolStripMenuItem_Click);
      if (this._SaveToolStripMenuItem != null)
        this._SaveToolStripMenuItem.Click -= eventHandler;
      this._SaveToolStripMenuItem = value;
      if (this._SaveToolStripMenuItem == null)
        return;
      this._SaveToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ToolStripSeparator ToolStripSeparator1
  {
    get => this._ToolStripSeparator1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStripSeparator1 = value;
  }

  internal virtual ToolStripMenuItem CloseToolStripMenuItem
  {
    get => this._CloseToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.CloseToolStripMenuItem_Click);
      if (this._CloseToolStripMenuItem != null)
        this._CloseToolStripMenuItem.Click -= eventHandler;
      this._CloseToolStripMenuItem = value;
      if (this._CloseToolStripMenuItem == null)
        return;
      this._CloseToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ToolStripDropDownButton ToolStripDropDownButton2
  {
    get => this._ToolStripDropDownButton2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStripDropDownButton2 = value;
  }

  internal virtual ToolStripMenuItem SearchToolStripMenuItem
  {
    get => this._SearchToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SearchToolStripMenuItem_Click);
      if (this._SearchToolStripMenuItem != null)
        this._SearchToolStripMenuItem.Click -= eventHandler;
      this._SearchToolStripMenuItem = value;
      if (this._SearchToolStripMenuItem == null)
        return;
      this._SearchToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem FindNextToolStripMenuItem
  {
    get => this._FindNextToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.FindNextToolStripMenuItem_Click);
      if (this._FindNextToolStripMenuItem != null)
        this._FindNextToolStripMenuItem.Click -= eventHandler;
      this._FindNextToolStripMenuItem = value;
      if (this._FindNextToolStripMenuItem == null)
        return;
      this._FindNextToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ToolStripSeparator ToolStripSeparator2
  {
    get => this._ToolStripSeparator2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._ToolStripSeparator2 = value;
  }

  internal virtual ToolStripMenuItem AddToolStripMenuItem
  {
    get => this._AddToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.AddToolStripMenuItem_Click);
      if (this._AddToolStripMenuItem != null)
        this._AddToolStripMenuItem.Click -= eventHandler;
      this._AddToolStripMenuItem = value;
      if (this._AddToolStripMenuItem == null)
        return;
      this._AddToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem RemoveToolStripMenuItem
  {
    get => this._RemoveToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.RemoveToolStripMenuItem_Click);
      if (this._RemoveToolStripMenuItem != null)
        this._RemoveToolStripMenuItem.Click -= eventHandler;
      this._RemoveToolStripMenuItem = value;
      if (this._RemoveToolStripMenuItem == null)
        return;
      this._RemoveToolStripMenuItem.Click += eventHandler;
    }
  }

  internal virtual ComboBox CB_ATKSPEED
  {
    get => this._CB_ATKSPEED;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_ATKSPEED = value;
  }

  internal virtual NumericUpDown NUD_ATK_MAX
  {
    get => this._NUD_ATK_MAX;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_ATK_MAX = value;
  }

  internal virtual NumericUpDown NUD_ATK_MIN
  {
    get => this._NUD_ATK_MIN;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_ATK_MIN = value;
  }

  internal virtual NumericUpDown NUD_RARITY
  {
    get => this._NUD_RARITY;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_RARITY = value;
  }

  internal virtual ComboBox CB_FLAG
  {
    get => this._CB_FLAG;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_FLAG = value;
  }

  internal virtual ComboBox CB_HANDED
  {
    get => this._CB_HANDED;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_HANDED = value;
  }

  internal virtual NumericUpDown NUD_DST_VALUE3
  {
    get => this._NUD_DST_VALUE3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_DST_VALUE3 = value;
  }

  internal virtual NumericUpDown NUD_DST_VALUE2
  {
    get => this._NUD_DST_VALUE2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_DST_VALUE2 = value;
  }

  internal virtual NumericUpDown NUD_DST_VALUE1
  {
    get => this._NUD_DST_VALUE1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._NUD_DST_VALUE1 = value;
  }

  internal virtual ComboBox CB_DST_EFFECT3
  {
    get => this._CB_DST_EFFECT3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_DST_EFFECT3 = value;
  }

  internal virtual ComboBox CB_DST_EFFECT2
  {
    get => this._CB_DST_EFFECT2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_DST_EFFECT2 = value;
  }

  internal virtual ComboBox CB_DST_EFFECT1
  {
    get => this._CB_DST_EFFECT1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_DST_EFFECT1 = value;
  }

  private void CheckUpdate()
  {
    if (!MyProject.Computer.Network.IsAvailable)
      return;
    string response1 = xHttp.GetResponse("http://xsedrika.co.de/Ruby/?From=Ruby_Item_Editor&Info=Version");
    string response2 = xHttp.GetResponse("http://xsedrika.co.de/Ruby/?From=Ruby_Item_Editor&Info=Download");
    if (Operators.CompareString(response1, "Beta 0.3", false) == 0 || MessageBox.Show("There is a new update available.\r\nWould you like to update ?", "Ruby - Update", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
      return;
    Process.Start(response2);
  }

  private void TResource()
  {
    while (true)
    {
      Resource.Clear();
      Thread.Sleep(1000);
    }
  }

  private void ItemEditor_Load(object sender, EventArgs e)
  {
    this.Icon = Ruby___Item_Editor.My.Resources.Resources.icon;
    if (!INI.InitSettings())
    {
      int num = (int) MessageBox.Show("Could not find Ruby.ini!", "Ruby - Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      Application.Exit();
    }
    INI.__FileName = INI.__FileName.Replace("\"", "");
    this.Text += " Beta 0.3";
  }

  private void ItemEditor_Shown(object sender, EventArgs e)
  {
    this.Panel1.Enabled = false;
    this.Panel2.Enabled = false;
    this.ToolStrip1.Enabled = false;
    this.ListView1.BeginUpdate();
    this.UpdateThread.Start();
    if (INI.__ClearResources)
      this.ResourceThread.Start();
    this.ToolStripStatusLabel1.Text = "Init Bindings";
    CFunction.InitBindings();
    this.ToolStripStatusLabel1.Text = "Loading defineWorld.h";
    ProjectCmn.LoadHeader("defineWorld.h", ref ResData.Text.ptrMapArray, "WI_");
    this.ToolStripStatusLabel1.Text = "Loading defineJob.h";
    ProjectCmn.LoadHeader("defineJob.h", ref ResData.Text.ptrJobArray, "JOB_");
    this.ToolStripStatusLabel1.Text = "Loading defineItem.h";
    ProjectCmn.LoadHeader("defineItem.h", ref ResData.Text.ptrIdArray, "II_");
    this.ToolStripStatusLabel1.Text = "Loading defineItemKind.h";
    ProjectCmn.LoadHeader("defineItemKind.h", ref ResData.Text.ptrItemKindArray, "WEAPON_");
    this.ToolStripStatusLabel1.Text = "Loading ticket.inc";
    ProjectCmn.LoadTicket("ticket.inc");
    if (INI.__NeedStringList)
    {
      this.ToolStripStatusLabel1.Text = "Loading propItem.txt.txt";
      ProjectCmn.LoadString("propItem.txt.txt");
    }
    this.ToolStripStatusLabel1.Text = "Loading " + INI.__FileName;
    ProjectCmn.LoadInc(INI.__FileName);
    this.ToolStripStatusLabel1.Text = "Loading MdlDyna.inc";
    ProjectCmn.LoadModel("mdlDyna.inc");
    this.ToolStripStatusLabel1.Text = "Adding Items";
    ProjectCmn.AddItems();
    this.ListView1.Sorting = SortOrder.Ascending;
    this.ListView1.Sort();
    Scanner.Unload();
    this.ToolStripStatusLabel1.Text = "Ready";
    this.ListView1.EndUpdate();
    this.ToolStrip1.Enabled = true;
    this.Panel1.Enabled = true;
    this.Panel2.Enabled = true;
  }

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  private void ItemEditor_FormClosing(object sender, FormClosingEventArgs e)
  {
    if (this.IsSaving)
    {
      int num = (int) MessageBox.Show("Please wait until all tasks have been completed. Otherwise, data loss can occur.", "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
      e.Cancel = true;
    }
    else
      ProjectData.EndApp();
  }

  private void ListView1_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
  {
    e.Cancel = true;
    e.NewWidth = this.ListView1.Columns[e.ColumnIndex].Width;
  }

  private void ListView1_Click(object sender, EventArgs e)
  {
    try
    {
      this.CurrentIndex = ProjectCmn.GetItemIndex(this.ListView1.SelectedItems[0].Text);
      ProjectCmn.GetItem(this.CurrentIndex);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
  {
    try
    {
      this.CurrentIndex = ProjectCmn.GetItemIndex(this.ListView1.SelectedItems[0].Text);
      ProjectCmn.GetItem(this.CurrentIndex);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.IsSaving)
    {
      int num = (int) MessageBox.Show("Please wait until all tasks have been completed. Otherwise, data loss can occur.", "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
    }
    else
      this.Close();
  }

  private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.IsSaving)
    {
      int num = (int) MessageBox.Show("The task is already in progress.", "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
    }
    else
    {
      this.Button1.Enabled = false;
      this.IsSaving = true;
      CFunction.Save();
      this.IsSaving = false;
      this.Button1.Enabled = true;
    }
  }

  private void Button1_Click(object sender, EventArgs e)
  {
    if (this.CurrentIndex <= -1)
      return;
    ProjectCmn.SetItem(this.CurrentIndex);
  }

  private void Button2_Click(object sender, EventArgs e)
  {
    if (this.CurrentIndex <= -1)
      return;
    ProjectCmn.GetItem(this.CurrentIndex);
  }

  private void SearchToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (!this.ToolStrip1.Enabled)
      return;
    string lower = Interaction.InputBox("Search Item", "Search").ToLower();
    if (Operators.CompareString(lower, "", false) == 0)
      return;
    this.SearchWord = lower;
    this.SearchIndex = 0;
    int searchIndex = this.SearchIndex;
    int num1 = checked (this.ListView1.Items.Count - 1);
    int index = searchIndex;
    while (index <= num1)
    {
      if (this.ListView1.Items[index].Text.ToLower().Contains(this.SearchWord))
      {
        this.ListView1.Items[index].Selected = true;
        this.ListView1.Items[index].EnsureVisible();
        this.ListView1.Items[index].Focused = true;
        this.SearchIndex = checked (index + 1);
        break;
      }
      checked { ++index; }
    }
    if (this.SearchIndex != 0)
      return;
    int num2 = (int) MessageBox.Show("No item was found.", "Ruby - Search", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
  }

  private void FindNextToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (!this.ToolStrip1.Enabled || Operators.CompareString(this.SearchWord, "", false) == 0)
      return;
    bool flag = false;
    int searchIndex = this.SearchIndex;
    int num = checked (this.ListView1.Items.Count - 1);
    int index = searchIndex;
    while (index <= num)
    {
      if (this.ListView1.Items[index].Text.ToLower().Contains(this.SearchWord))
      {
        this.ListView1.Items[index].Selected = true;
        this.ListView1.Items[index].EnsureVisible();
        this.ListView1.Items[index].Focused = true;
        this.SearchIndex = checked (index + 1);
        flag = true;
        break;
      }
      checked { ++index; }
    }
    if (flag)
      return;
    this.SearchIndex = 0;
  }

  private void RemoveToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.ListView1.SelectedItems.Count <= 0)
      return;
    int index = this.ListView1.SelectedItems[0].Index;
    string text = this.ListView1.Items[index].Text;
    if (MessageBox.Show($"Are you sure that you want to remove \"{text}\" ?", "Ruby", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
      return;
    int itemIndex = ProjectCmn.GetItemIndex(text);
    string itemString = CItem.GetItemString(Conversions.ToString(ResData.Item[itemIndex].szName));
    int ticketIndex = ProjectCmn.GetTicketIndex(itemString);
    int num = ResData.Text.ptrStringArray.IndexOf((object) itemString);
    ResData.Text.ptrStringArray.RemoveAt(checked (num - 1));
    ResData.Text.ptrStringArray.RemoveAt(checked (num - 1));
    ResData.Text.ptrStringArray.RemoveAt(checked (num - 1));
    ResData.Text.ptrStringArray.RemoveAt(checked (num - 1));
    ResData.Item[itemIndex] = new ResData.xItem();
    if (ticketIndex > -1)
      ResData.Ticket[ticketIndex] = new ResData.xTicket();
    this.CurrentIndex = -1;
    this.ListView1.Items[index].Remove();
    this.ToolStripStatusLabel1.Text = $"Removed \"{itemString}\"";
  }

  private void AddToolStripMenuItem_Click(object sender, EventArgs e)
  {
    MyProject.Forms.FrmAddItem.Show();
  }
}
