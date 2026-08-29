using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ruby___Item_Editor.My;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor;

[DesignerGenerated]
public class FrmAddItem : Form
{
  private IContainer components;
  [AccessedThroughProperty("CB_ITEMTYP")]
  private ComboBox _CB_ITEMTYP;
  [AccessedThroughProperty("Label1")]
  private Label _Label1;
  [AccessedThroughProperty("Label16")]
  private Label _Label16;
  [AccessedThroughProperty("TB_ICON")]
  private TextBox _TB_ICON;
  [AccessedThroughProperty("Label2")]
  private Label _Label2;
  [AccessedThroughProperty("TB_Name")]
  private TextBox _TB_Name;
  [AccessedThroughProperty("Label3")]
  private Label _Label3;
  [AccessedThroughProperty("Label13")]
  private Label _Label13;
  [AccessedThroughProperty("TB_ID")]
  private TextBox _TB_ID;
  [AccessedThroughProperty("TB_FLAG")]
  private TextBox _TB_FLAG;
  [AccessedThroughProperty("Label4")]
  private Label _Label4;
  [AccessedThroughProperty("Label12")]
  private Label _Label12;
  [AccessedThroughProperty("TB_Description")]
  private TextBox _TB_Description;
  [AccessedThroughProperty("TB_MAXPACK")]
  private TextBox _TB_MAXPACK;
  [AccessedThroughProperty("TB_Level")]
  private TextBox _TB_Level;
  [AccessedThroughProperty("Label11")]
  private Label _Label11;
  [AccessedThroughProperty("Label5")]
  private Label _Label5;
  [AccessedThroughProperty("TB_RARITY")]
  private TextBox _TB_RARITY;
  [AccessedThroughProperty("Label7")]
  private Label _Label7;
  [AccessedThroughProperty("Label10")]
  private Label _Label10;
  [AccessedThroughProperty("TB_PRICE")]
  private TextBox _TB_PRICE;
  [AccessedThroughProperty("TB_SHOPABLE")]
  private TextBox _TB_SHOPABLE;
  [AccessedThroughProperty("Label9")]
  private Label _Label9;
  [AccessedThroughProperty("Label8")]
  private Label _Label8;
  [AccessedThroughProperty("GroupBox1")]
  private GroupBox _GroupBox1;
  [AccessedThroughProperty("Label21")]
  private Label _Label21;
  [AccessedThroughProperty("TB_DST_VALUE3")]
  private TextBox _TB_DST_VALUE3;
  [AccessedThroughProperty("Label22")]
  private Label _Label22;
  [AccessedThroughProperty("TB_DST_EFFECT3")]
  private TextBox _TB_DST_EFFECT3;
  [AccessedThroughProperty("Label19")]
  private Label _Label19;
  [AccessedThroughProperty("TB_DST_VALUE2")]
  private TextBox _TB_DST_VALUE2;
  [AccessedThroughProperty("Label20")]
  private Label _Label20;
  [AccessedThroughProperty("TB_DST_EFFECT2")]
  private TextBox _TB_DST_EFFECT2;
  [AccessedThroughProperty("Label18")]
  private Label _Label18;
  [AccessedThroughProperty("TB_DST_VALUE1")]
  private TextBox _TB_DST_VALUE1;
  [AccessedThroughProperty("Label17")]
  private Label _Label17;
  [AccessedThroughProperty("TB_DST_EFFECT1")]
  private TextBox _TB_DST_EFFECT1;
  [AccessedThroughProperty("Label15")]
  private Label _Label15;
  [AccessedThroughProperty("TB_HANDED")]
  private TextBox _TB_HANDED;
  [AccessedThroughProperty("TB_ATK_MIN")]
  private TextBox _TB_ATK_MIN;
  [AccessedThroughProperty("Label14")]
  private Label _Label14;
  [AccessedThroughProperty("TB_ATK_MAX")]
  private TextBox _TB_ATK_MAX;
  [AccessedThroughProperty("Label6")]
  private Label _Label6;
  [AccessedThroughProperty("Label23")]
  private Label _Label23;
  [AccessedThroughProperty("Button1")]
  private Button _Button1;
  [AccessedThroughProperty("CB_JOB")]
  private ComboBox _CB_JOB;
  [AccessedThroughProperty("CB_GENDER")]
  private ComboBox _CB_GENDER;
  [AccessedThroughProperty("CB_ATKSPEED")]
  private ComboBox _CB_ATKSPEED;

  public FrmAddItem()
  {
    this.Load += new EventHandler(this.FrmAddItem_Load);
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
    this.CB_ITEMTYP = new ComboBox();
    this.Label1 = new Label();
    this.Label16 = new Label();
    this.TB_ICON = new TextBox();
    this.Label2 = new Label();
    this.TB_Name = new TextBox();
    this.Label3 = new Label();
    this.Label13 = new Label();
    this.TB_ID = new TextBox();
    this.TB_FLAG = new TextBox();
    this.Label4 = new Label();
    this.Label12 = new Label();
    this.TB_Description = new TextBox();
    this.TB_MAXPACK = new TextBox();
    this.TB_Level = new TextBox();
    this.Label11 = new Label();
    this.Label5 = new Label();
    this.TB_RARITY = new TextBox();
    this.Label7 = new Label();
    this.Label10 = new Label();
    this.TB_PRICE = new TextBox();
    this.TB_SHOPABLE = new TextBox();
    this.Label9 = new Label();
    this.Label8 = new Label();
    this.GroupBox1 = new GroupBox();
    this.CB_ATKSPEED = new ComboBox();
    this.CB_JOB = new ComboBox();
    this.CB_GENDER = new ComboBox();
    this.Label21 = new Label();
    this.TB_DST_VALUE3 = new TextBox();
    this.Label22 = new Label();
    this.TB_DST_EFFECT3 = new TextBox();
    this.Label19 = new Label();
    this.TB_DST_VALUE2 = new TextBox();
    this.Label20 = new Label();
    this.TB_DST_EFFECT2 = new TextBox();
    this.Label18 = new Label();
    this.TB_DST_VALUE1 = new TextBox();
    this.Label17 = new Label();
    this.TB_DST_EFFECT1 = new TextBox();
    this.Label15 = new Label();
    this.TB_HANDED = new TextBox();
    this.TB_ATK_MIN = new TextBox();
    this.Label14 = new Label();
    this.TB_ATK_MAX = new TextBox();
    this.Label6 = new Label();
    this.Label23 = new Label();
    this.Button1 = new Button();
    this.GroupBox1.SuspendLayout();
    this.SuspendLayout();
    this.CB_ITEMTYP.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_ITEMTYP.FormattingEnabled = true;
    this.CB_ITEMTYP.Items.AddRange(new object[1]
    {
      (object) "Weapon (Sword)"
    });
    ComboBox cbItemtyp1 = this.CB_ITEMTYP;
    Point point1 = new Point(77, 12);
    Point point2 = point1;
    cbItemtyp1.Location = point2;
    this.CB_ITEMTYP.Name = "CB_ITEMTYP";
    ComboBox cbItemtyp2 = this.CB_ITEMTYP;
    Size size1 = new Size(179, 21);
    Size size2 = size1;
    cbItemtyp2.Size = size2;
    this.CB_ITEMTYP.TabIndex = 0;
    this.Label1.AutoSize = true;
    Label label1_1 = this.Label1;
    point1 = new Point(12, 15);
    Point point3 = point1;
    label1_1.Location = point3;
    this.Label1.Name = "Label1";
    Label label1_2 = this.Label1;
    size1 = new Size(51, 13);
    Size size3 = size1;
    label1_2.Size = size3;
    this.Label1.TabIndex = 1;
    this.Label1.Text = "Item Typ:";
    this.Label16.AutoSize = true;
    Label label16_1 = this.Label16;
    point1 = new Point(6, 205);
    Point point4 = point1;
    label16_1.Location = point4;
    this.Label16.Name = "Label16";
    Label label16_2 = this.Label16;
    size1 = new Size(31 /*0x1F*/, 13);
    Size size4 = size1;
    label16_2.Size = size4;
    this.Label16.TabIndex = 58;
    this.Label16.Text = "Icon:";
    TextBox tbIcon1 = this.TB_ICON;
    point1 = new Point(71, 202);
    Point point5 = point1;
    tbIcon1.Location = point5;
    this.TB_ICON.Name = "TB_ICON";
    TextBox tbIcon2 = this.TB_ICON;
    size1 = new Size(161, 20);
    Size size5 = size1;
    tbIcon2.Size = size5;
    this.TB_ICON.TabIndex = 57;
    this.TB_ICON.TextAlign = HorizontalAlignment.Center;
    this.Label2.AutoSize = true;
    Label label2_1 = this.Label2;
    point1 = new Point(6, 22);
    Point point6 = point1;
    label2_1.Location = point6;
    this.Label2.Name = "Label2";
    Label label2_2 = this.Label2;
    size1 = new Size(21, 13);
    Size size6 = size1;
    label2_2.Size = size6;
    this.Label2.TabIndex = 35;
    this.Label2.Text = "ID:";
    TextBox tbName1 = this.TB_Name;
    point1 = new Point(71, 45);
    Point point7 = point1;
    tbName1.Location = point7;
    this.TB_Name.Name = "TB_Name";
    TextBox tbName2 = this.TB_Name;
    size1 = new Size(161, 20);
    Size size7 = size1;
    tbName2.Size = size7;
    this.TB_Name.TabIndex = 37;
    this.Label3.AutoSize = true;
    Label label3_1 = this.Label3;
    point1 = new Point(6, 48 /*0x30*/);
    Point point8 = point1;
    label3_1.Location = point8;
    this.Label3.Name = "Label3";
    Label label3_2 = this.Label3;
    size1 = new Size(38, 13);
    Size size8 = size1;
    label3_2.Size = size8;
    this.Label3.TabIndex = 38;
    this.Label3.Text = "Name:";
    this.Label13.AutoSize = true;
    Label label13_1 = this.Label13;
    point1 = new Point(144 /*0x90*/, 179);
    Point point9 = point1;
    label13_1.Location = point9;
    this.Label13.Name = "Label13";
    Label label13_2 = this.Label13;
    size1 = new Size(30, 13);
    Size size9 = size1;
    label13_2.Size = size9;
    this.Label13.TabIndex = 56;
    this.Label13.Text = "Flag:";
    this.TB_ID.Enabled = false;
    TextBox tbId1 = this.TB_ID;
    point1 = new Point(71, 19);
    Point point10 = point1;
    tbId1.Location = point10;
    this.TB_ID.Name = "TB_ID";
    TextBox tbId2 = this.TB_ID;
    size1 = new Size(71, 20);
    Size size10 = size1;
    tbId2.Size = size10;
    this.TB_ID.TabIndex = 36;
    this.TB_ID.TextAlign = HorizontalAlignment.Center;
    TextBox tbFlag1 = this.TB_FLAG;
    point1 = new Point(188, 176 /*0xB0*/);
    Point point11 = point1;
    tbFlag1.Location = point11;
    this.TB_FLAG.Name = "TB_FLAG";
    TextBox tbFlag2 = this.TB_FLAG;
    size1 = new Size(44, 20);
    Size size11 = size1;
    tbFlag2.Size = size11;
    this.TB_FLAG.TabIndex = 55;
    this.TB_FLAG.TextAlign = HorizontalAlignment.Center;
    this.Label4.AutoSize = true;
    Label label4_1 = this.Label4;
    point1 = new Point(6, 74);
    Point point12 = point1;
    label4_1.Location = point12;
    this.Label4.Name = "Label4";
    Label label4_2 = this.Label4;
    size1 = new Size(63 /*0x3F*/, 13);
    Size size12 = size1;
    label4_2.Size = size12;
    this.Label4.TabIndex = 39;
    this.Label4.Text = "Description:";
    this.Label12.AutoSize = true;
    Label label12_1 = this.Label12;
    point1 = new Point(6, 179);
    Point point13 = point1;
    label12_1.Location = point13;
    this.Label12.Name = "Label12";
    Label label12_2 = this.Label12;
    size1 = new Size(58, 13);
    Size size13 = size1;
    label12_2.Size = size13;
    this.Label12.TabIndex = 54;
    this.Label12.Text = "Max Pack:";
    TextBox tbDescription1 = this.TB_Description;
    point1 = new Point(71, 71);
    Point point14 = point1;
    tbDescription1.Location = point14;
    this.TB_Description.Name = "TB_Description";
    TextBox tbDescription2 = this.TB_Description;
    size1 = new Size(161, 20);
    Size size14 = size1;
    tbDescription2.Size = size14;
    this.TB_Description.TabIndex = 40;
    TextBox tbMaxpack1 = this.TB_MAXPACK;
    point1 = new Point(71, 176 /*0xB0*/);
    Point point15 = point1;
    tbMaxpack1.Location = point15;
    this.TB_MAXPACK.Name = "TB_MAXPACK";
    TextBox tbMaxpack2 = this.TB_MAXPACK;
    size1 = new Size(44, 20);
    Size size15 = size1;
    tbMaxpack2.Size = size15;
    this.TB_MAXPACK.TabIndex = 53;
    this.TB_MAXPACK.TextAlign = HorizontalAlignment.Center;
    TextBox tbLevel1 = this.TB_Level;
    point1 = new Point(188, 19);
    Point point16 = point1;
    tbLevel1.Location = point16;
    this.TB_Level.Name = "TB_Level";
    TextBox tbLevel2 = this.TB_Level;
    size1 = new Size(44, 20);
    Size size16 = size1;
    tbLevel2.Size = size16;
    this.TB_Level.TabIndex = 41;
    this.TB_Level.TextAlign = HorizontalAlignment.Center;
    this.Label11.AutoSize = true;
    Label label11_1 = this.Label11;
    point1 = new Point(144 /*0x90*/, 153);
    Point point17 = point1;
    label11_1.Location = point17;
    this.Label11.Name = "Label11";
    Label label11_2 = this.Label11;
    size1 = new Size(37, 13);
    Size size17 = size1;
    label11_2.Size = size17;
    this.Label11.TabIndex = 52;
    this.Label11.Text = "Rarity:";
    this.Label5.AutoSize = true;
    Label label5_1 = this.Label5;
    point1 = new Point(148, 22);
    Point point18 = point1;
    label5_1.Location = point18;
    this.Label5.Name = "Label5";
    Label label5_2 = this.Label5;
    size1 = new Size(36, 13);
    Size size18 = size1;
    label5_2.Size = size18;
    this.Label5.TabIndex = 42;
    this.Label5.Text = "Level:";
    TextBox tbRarity1 = this.TB_RARITY;
    point1 = new Point(188, 150);
    Point point19 = point1;
    tbRarity1.Location = point19;
    this.TB_RARITY.Name = "TB_RARITY";
    TextBox tbRarity2 = this.TB_RARITY;
    size1 = new Size(44, 20);
    Size size19 = size1;
    tbRarity2.Size = size19;
    this.TB_RARITY.TabIndex = 51;
    this.TB_RARITY.TextAlign = HorizontalAlignment.Center;
    this.Label7.AutoSize = true;
    Label label7_1 = this.Label7;
    point1 = new Point(6, 101);
    Point point20 = point1;
    label7_1.Location = point20;
    this.Label7.Name = "Label7";
    Label label7_2 = this.Label7;
    size1 = new Size(34, 13);
    Size size20 = size1;
    label7_2.Size = size20;
    this.Label7.TabIndex = 44;
    this.Label7.Text = "Price:";
    this.Label10.AutoSize = true;
    Label label10_1 = this.Label10;
    point1 = new Point(6, 153);
    Point point21 = point1;
    label10_1.Location = point21;
    this.Label10.Name = "Label10";
    Label label10_2 = this.Label10;
    size1 = new Size(55, 13);
    Size size21 = size1;
    label10_2.Size = size21;
    this.Label10.TabIndex = 50;
    this.Label10.Text = "Shopable:";
    TextBox tbPrice1 = this.TB_PRICE;
    point1 = new Point(71, 98);
    Point point22 = point1;
    tbPrice1.Location = point22;
    this.TB_PRICE.Name = "TB_PRICE";
    TextBox tbPrice2 = this.TB_PRICE;
    size1 = new Size(161, 20);
    Size size22 = size1;
    tbPrice2.Size = size22;
    this.TB_PRICE.TabIndex = 43;
    this.TB_PRICE.TextAlign = HorizontalAlignment.Center;
    TextBox tbShopable1 = this.TB_SHOPABLE;
    point1 = new Point(71, 150);
    Point point23 = point1;
    tbShopable1.Location = point23;
    this.TB_SHOPABLE.Name = "TB_SHOPABLE";
    TextBox tbShopable2 = this.TB_SHOPABLE;
    size1 = new Size(44, 20);
    Size size23 = size1;
    tbShopable2.Size = size23;
    this.TB_SHOPABLE.TabIndex = 49;
    this.TB_SHOPABLE.TextAlign = HorizontalAlignment.Center;
    this.Label9.AutoSize = true;
    Label label9_1 = this.Label9;
    point1 = new Point(6, (int) sbyte.MaxValue);
    Point point24 = point1;
    label9_1.Location = point24;
    this.Label9.Name = "Label9";
    Label label9_2 = this.Label9;
    size1 = new Size(45, 13);
    Size size24 = size1;
    label9_2.Size = size24;
    this.Label9.TabIndex = 46;
    this.Label9.Text = "Gender:";
    this.Label8.AutoSize = true;
    Label label8_1 = this.Label8;
    point1 = new Point(144 /*0x90*/, (int) sbyte.MaxValue);
    Point point25 = point1;
    label8_1.Location = point25;
    this.Label8.Name = "Label8";
    Label label8_2 = this.Label8;
    size1 = new Size(27, 13);
    Size size25 = size1;
    label8_2.Size = size25;
    this.Label8.TabIndex = 45;
    this.Label8.Text = "Job:";
    this.GroupBox1.Controls.Add((Control) this.CB_ATKSPEED);
    this.GroupBox1.Controls.Add((Control) this.CB_JOB);
    this.GroupBox1.Controls.Add((Control) this.CB_GENDER);
    this.GroupBox1.Controls.Add((Control) this.Label21);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_VALUE3);
    this.GroupBox1.Controls.Add((Control) this.Label22);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_EFFECT3);
    this.GroupBox1.Controls.Add((Control) this.Label19);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_VALUE2);
    this.GroupBox1.Controls.Add((Control) this.Label20);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_EFFECT2);
    this.GroupBox1.Controls.Add((Control) this.Label18);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_VALUE1);
    this.GroupBox1.Controls.Add((Control) this.Label17);
    this.GroupBox1.Controls.Add((Control) this.TB_DST_EFFECT1);
    this.GroupBox1.Controls.Add((Control) this.Label15);
    this.GroupBox1.Controls.Add((Control) this.TB_HANDED);
    this.GroupBox1.Controls.Add((Control) this.TB_ATK_MIN);
    this.GroupBox1.Controls.Add((Control) this.Label14);
    this.GroupBox1.Controls.Add((Control) this.TB_ATK_MAX);
    this.GroupBox1.Controls.Add((Control) this.Label6);
    this.GroupBox1.Controls.Add((Control) this.Label23);
    this.GroupBox1.Controls.Add((Control) this.Label2);
    this.GroupBox1.Controls.Add((Control) this.Label8);
    this.GroupBox1.Controls.Add((Control) this.Label16);
    this.GroupBox1.Controls.Add((Control) this.TB_ICON);
    this.GroupBox1.Controls.Add((Control) this.Label9);
    this.GroupBox1.Controls.Add((Control) this.TB_SHOPABLE);
    this.GroupBox1.Controls.Add((Control) this.TB_Name);
    this.GroupBox1.Controls.Add((Control) this.TB_PRICE);
    this.GroupBox1.Controls.Add((Control) this.Label3);
    this.GroupBox1.Controls.Add((Control) this.Label10);
    this.GroupBox1.Controls.Add((Control) this.Label13);
    this.GroupBox1.Controls.Add((Control) this.Label7);
    this.GroupBox1.Controls.Add((Control) this.TB_ID);
    this.GroupBox1.Controls.Add((Control) this.TB_RARITY);
    this.GroupBox1.Controls.Add((Control) this.TB_FLAG);
    this.GroupBox1.Controls.Add((Control) this.Label5);
    this.GroupBox1.Controls.Add((Control) this.Label4);
    this.GroupBox1.Controls.Add((Control) this.Label11);
    this.GroupBox1.Controls.Add((Control) this.Label12);
    this.GroupBox1.Controls.Add((Control) this.TB_Level);
    this.GroupBox1.Controls.Add((Control) this.TB_Description);
    this.GroupBox1.Controls.Add((Control) this.TB_MAXPACK);
    GroupBox groupBox1_1 = this.GroupBox1;
    point1 = new Point(12, 39);
    Point point26 = point1;
    groupBox1_1.Location = point26;
    this.GroupBox1.Name = "GroupBox1";
    GroupBox groupBox1_2 = this.GroupBox1;
    size1 = new Size(244, 365);
    Size size26 = size1;
    groupBox1_2.Size = size26;
    this.GroupBox1.TabIndex = 61;
    this.GroupBox1.TabStop = false;
    this.GroupBox1.Text = "Settings";
    this.CB_ATKSPEED.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_ATKSPEED.DropDownWidth = 100;
    this.CB_ATKSPEED.FormattingEnabled = true;
    this.CB_ATKSPEED.Items.AddRange(new object[5]
    {
      (object) "Very slow",
      (object) "Slow",
      (object) "Normal",
      (object) "Fast",
      (object) "Very fast"
    });
    ComboBox cbAtkspeed1 = this.CB_ATKSPEED;
    point1 = new Point(71, 254);
    Point point27 = point1;
    cbAtkspeed1.Location = point27;
    this.CB_ATKSPEED.Name = "CB_ATKSPEED";
    ComboBox cbAtkspeed2 = this.CB_ATKSPEED;
    size1 = new Size(44, 21);
    Size size27 = size1;
    cbAtkspeed2.Size = size27;
    this.CB_ATKSPEED.TabIndex = 80 /*0x50*/;
    this.CB_JOB.DropDownStyle = ComboBoxStyle.DropDownList;
    this.CB_JOB.DropDownWidth = 125;
    this.CB_JOB.FormattingEnabled = true;
    this.CB_JOB.Items.AddRange(new object[38]
    {
      (object) "=",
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
    point1 = new Point(188, 124);
    Point point28 = point1;
    cbJob1.Location = point28;
    this.CB_JOB.Name = "CB_JOB";
    ComboBox cbJob2 = this.CB_JOB;
    size1 = new Size(44, 21);
    Size size28 = size1;
    cbJob2.Size = size28;
    this.CB_JOB.TabIndex = 79;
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
    point1 = new Point(71, 124);
    Point point29 = point1;
    cbGender1.Location = point29;
    this.CB_GENDER.Name = "CB_GENDER";
    ComboBox cbGender2 = this.CB_GENDER;
    size1 = new Size(44, 21);
    Size size29 = size1;
    cbGender2.Size = size29;
    this.CB_GENDER.TabIndex = 63 /*0x3F*/;
    this.Label21.AutoSize = true;
    Label label21_1 = this.Label21;
    point1 = new Point(134, 335);
    Point point30 = point1;
    label21_1.Location = point30;
    this.Label21.Name = "Label21";
    Label label21_2 = this.Label21;
    size1 = new Size(46, 13);
    Size size30 = size1;
    label21_2.Size = size30;
    this.Label21.TabIndex = 78;
    this.Label21.Text = "Value 3:";
    TextBox tbDstValuE3_1 = this.TB_DST_VALUE3;
    point1 = new Point(188, 332);
    Point point31 = point1;
    tbDstValuE3_1.Location = point31;
    this.TB_DST_VALUE3.Name = "TB_DST_VALUE3";
    TextBox tbDstValuE3_2 = this.TB_DST_VALUE3;
    size1 = new Size(44, 20);
    Size size31 = size1;
    tbDstValuE3_2.Size = size31;
    this.TB_DST_VALUE3.TabIndex = 77;
    this.TB_DST_VALUE3.TextAlign = HorizontalAlignment.Center;
    this.Label22.AutoSize = true;
    Label label22_1 = this.Label22;
    point1 = new Point(6, 335);
    Point point32 = point1;
    label22_1.Location = point32;
    this.Label22.Name = "Label22";
    Label label22_2 = this.Label22;
    size1 = new Size(47, 13);
    Size size32 = size1;
    label22_2.Size = size32;
    this.Label22.TabIndex = 76;
    this.Label22.Text = "Effect 3:";
    TextBox tbDstEffecT3_1 = this.TB_DST_EFFECT3;
    point1 = new Point(71, 332);
    Point point33 = point1;
    tbDstEffecT3_1.Location = point33;
    this.TB_DST_EFFECT3.Name = "TB_DST_EFFECT3";
    TextBox tbDstEffecT3_2 = this.TB_DST_EFFECT3;
    size1 = new Size(44, 20);
    Size size33 = size1;
    tbDstEffecT3_2.Size = size33;
    this.TB_DST_EFFECT3.TabIndex = 75;
    this.TB_DST_EFFECT3.TextAlign = HorizontalAlignment.Center;
    this.Label19.AutoSize = true;
    Label label19_1 = this.Label19;
    point1 = new Point(134, 309);
    Point point34 = point1;
    label19_1.Location = point34;
    this.Label19.Name = "Label19";
    Label label19_2 = this.Label19;
    size1 = new Size(46, 13);
    Size size34 = size1;
    label19_2.Size = size34;
    this.Label19.TabIndex = 74;
    this.Label19.Text = "Value 2:";
    TextBox tbDstValuE2_1 = this.TB_DST_VALUE2;
    point1 = new Point(188, 306);
    Point point35 = point1;
    tbDstValuE2_1.Location = point35;
    this.TB_DST_VALUE2.Name = "TB_DST_VALUE2";
    TextBox tbDstValuE2_2 = this.TB_DST_VALUE2;
    size1 = new Size(44, 20);
    Size size35 = size1;
    tbDstValuE2_2.Size = size35;
    this.TB_DST_VALUE2.TabIndex = 73;
    this.TB_DST_VALUE2.TextAlign = HorizontalAlignment.Center;
    this.Label20.AutoSize = true;
    Label label20_1 = this.Label20;
    point1 = new Point(6, 309);
    Point point36 = point1;
    label20_1.Location = point36;
    this.Label20.Name = "Label20";
    Label label20_2 = this.Label20;
    size1 = new Size(47, 13);
    Size size36 = size1;
    label20_2.Size = size36;
    this.Label20.TabIndex = 72;
    this.Label20.Text = "Effect 2:";
    TextBox tbDstEffecT2_1 = this.TB_DST_EFFECT2;
    point1 = new Point(71, 306);
    Point point37 = point1;
    tbDstEffecT2_1.Location = point37;
    this.TB_DST_EFFECT2.Name = "TB_DST_EFFECT2";
    TextBox tbDstEffecT2_2 = this.TB_DST_EFFECT2;
    size1 = new Size(44, 20);
    Size size37 = size1;
    tbDstEffecT2_2.Size = size37;
    this.TB_DST_EFFECT2.TabIndex = 71;
    this.TB_DST_EFFECT2.TextAlign = HorizontalAlignment.Center;
    this.Label18.AutoSize = true;
    Label label18_1 = this.Label18;
    point1 = new Point(134, 283);
    Point point38 = point1;
    label18_1.Location = point38;
    this.Label18.Name = "Label18";
    Label label18_2 = this.Label18;
    size1 = new Size(46, 13);
    Size size38 = size1;
    label18_2.Size = size38;
    this.Label18.TabIndex = 70;
    this.Label18.Text = "Value 1:";
    TextBox tbDstValuE1_1 = this.TB_DST_VALUE1;
    point1 = new Point(188, 280);
    Point point39 = point1;
    tbDstValuE1_1.Location = point39;
    this.TB_DST_VALUE1.Name = "TB_DST_VALUE1";
    TextBox tbDstValuE1_2 = this.TB_DST_VALUE1;
    size1 = new Size(44, 20);
    Size size39 = size1;
    tbDstValuE1_2.Size = size39;
    this.TB_DST_VALUE1.TabIndex = 69;
    this.TB_DST_VALUE1.TextAlign = HorizontalAlignment.Center;
    this.Label17.AutoSize = true;
    Label label17_1 = this.Label17;
    point1 = new Point(6, 283);
    Point point40 = point1;
    label17_1.Location = point40;
    this.Label17.Name = "Label17";
    Label label17_2 = this.Label17;
    size1 = new Size(47, 13);
    Size size40 = size1;
    label17_2.Size = size40;
    this.Label17.TabIndex = 68;
    this.Label17.Text = "Effect 1:";
    TextBox tbDstEffecT1_1 = this.TB_DST_EFFECT1;
    point1 = new Point(71, 280);
    Point point41 = point1;
    tbDstEffecT1_1.Location = point41;
    this.TB_DST_EFFECT1.Name = "TB_DST_EFFECT1";
    TextBox tbDstEffecT1_2 = this.TB_DST_EFFECT1;
    size1 = new Size(44, 20);
    Size size41 = size1;
    tbDstEffecT1_2.Size = size41;
    this.TB_DST_EFFECT1.TabIndex = 67;
    this.TB_DST_EFFECT1.TextAlign = HorizontalAlignment.Center;
    this.Label15.AutoSize = true;
    Label label15_1 = this.Label15;
    point1 = new Point(134, 257);
    Point point42 = point1;
    label15_1.Location = point42;
    this.Label15.Name = "Label15";
    Label label15_2 = this.Label15;
    size1 = new Size(48 /*0x30*/, 13);
    Size size42 = size1;
    label15_2.Size = size42;
    this.Label15.TabIndex = 66;
    this.Label15.Text = "Handed:";
    TextBox tbHanded1 = this.TB_HANDED;
    point1 = new Point(188, 254);
    Point point43 = point1;
    tbHanded1.Location = point43;
    this.TB_HANDED.Name = "TB_HANDED";
    TextBox tbHanded2 = this.TB_HANDED;
    size1 = new Size(44, 20);
    Size size43 = size1;
    tbHanded2.Size = size43;
    this.TB_HANDED.TabIndex = 65;
    this.TB_HANDED.TextAlign = HorizontalAlignment.Center;
    TextBox tbAtkMin1 = this.TB_ATK_MIN;
    point1 = new Point(71, 228);
    Point point44 = point1;
    tbAtkMin1.Location = point44;
    this.TB_ATK_MIN.Name = "TB_ATK_MIN";
    TextBox tbAtkMin2 = this.TB_ATK_MIN;
    size1 = new Size(71, 20);
    Size size44 = size1;
    tbAtkMin2.Size = size44;
    this.TB_ATK_MIN.TabIndex = 59;
    this.TB_ATK_MIN.TextAlign = HorizontalAlignment.Center;
    this.Label14.AutoSize = true;
    Label label14_1 = this.Label14;
    point1 = new Point(6, 257);
    Point point45 = point1;
    label14_1.Location = point45;
    this.Label14.Name = "Label14";
    Label label14_2 = this.Label14;
    size1 = new Size(65, 13);
    Size size45 = size1;
    label14_2.Size = size45;
    this.Label14.TabIndex = 64 /*0x40*/;
    this.Label14.Text = "ATK Speed:";
    TextBox tbAtkMax1 = this.TB_ATK_MAX;
    point1 = new Point(161, 228);
    Point point46 = point1;
    tbAtkMax1.Location = point46;
    this.TB_ATK_MAX.Name = "TB_ATK_MAX";
    TextBox tbAtkMax2 = this.TB_ATK_MAX;
    size1 = new Size(71, 20);
    Size size46 = size1;
    tbAtkMax2.Size = size46;
    this.TB_ATK_MAX.TabIndex = 60;
    this.TB_ATK_MAX.TextAlign = HorizontalAlignment.Center;
    this.Label6.AutoSize = true;
    Label label6_1 = this.Label6;
    point1 = new Point(6, 231);
    Point point47 = point1;
    label6_1.Location = point47;
    this.Label6.Name = "Label6";
    Label label6_2 = this.Label6;
    size1 = new Size(57, 13);
    Size size47 = size1;
    label6_2.Size = size47;
    this.Label6.TabIndex = 61;
    this.Label6.Text = "ATK/DEF:";
    this.Label23.AutoSize = true;
    Label label23_1 = this.Label23;
    point1 = new Point(144 /*0x90*/, 231);
    Point point48 = point1;
    label23_1.Location = point48;
    this.Label23.Name = "Label23";
    Label label23_2 = this.Label23;
    size1 = new Size(14, 13);
    Size size48 = size1;
    label23_2.Size = size48;
    this.Label23.TabIndex = 62;
    this.Label23.Text = "~";
    this.Button1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    Button button1_1 = this.Button1;
    point1 = new Point(12, 410);
    Point point49 = point1;
    button1_1.Location = point49;
    this.Button1.Name = "Button1";
    Button button1_2 = this.Button1;
    size1 = new Size(244, 34);
    Size size49 = size1;
    button1_2.Size = size49;
    this.Button1.TabIndex = 62;
    this.Button1.Text = "Add Item";
    this.Button1.UseVisualStyleBackColor = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    size1 = new Size(266, 452);
    this.ClientSize = size1;
    this.Controls.Add((Control) this.Button1);
    this.Controls.Add((Control) this.GroupBox1);
    this.Controls.Add((Control) this.Label1);
    this.Controls.Add((Control) this.CB_ITEMTYP);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.MaximizeBox = false;
    this.Name = nameof (FrmAddItem);
    this.ShowInTaskbar = false;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "Add new Item";
    this.GroupBox1.ResumeLayout(false);
    this.GroupBox1.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  internal virtual ComboBox CB_ITEMTYP
  {
    get => this._CB_ITEMTYP;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_ITEMTYP = value;
  }

  internal virtual Label Label1
  {
    get => this._Label1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label1 = value;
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

  internal virtual Label Label2
  {
    get => this._Label2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label2 = value;
  }

  internal virtual TextBox TB_Name
  {
    get => this._TB_Name;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_Name = value;
  }

  internal virtual Label Label3
  {
    get => this._Label3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label3 = value;
  }

  internal virtual Label Label13
  {
    get => this._Label13;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label13 = value;
  }

  internal virtual TextBox TB_ID
  {
    get => this._TB_ID;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_ID = value;
  }

  internal virtual TextBox TB_FLAG
  {
    get => this._TB_FLAG;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_FLAG = value;
  }

  internal virtual Label Label4
  {
    get => this._Label4;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label4 = value;
  }

  internal virtual Label Label12
  {
    get => this._Label12;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label12 = value;
  }

  internal virtual TextBox TB_Description
  {
    get => this._TB_Description;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_Description = value;
  }

  internal virtual TextBox TB_MAXPACK
  {
    get => this._TB_MAXPACK;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_MAXPACK = value;
  }

  internal virtual TextBox TB_Level
  {
    get => this._TB_Level;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_Level = value;
  }

  internal virtual Label Label11
  {
    get => this._Label11;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label11 = value;
  }

  internal virtual Label Label5
  {
    get => this._Label5;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label5 = value;
  }

  internal virtual TextBox TB_RARITY
  {
    get => this._TB_RARITY;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_RARITY = value;
  }

  internal virtual Label Label7
  {
    get => this._Label7;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label7 = value;
  }

  internal virtual Label Label10
  {
    get => this._Label10;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label10 = value;
  }

  internal virtual TextBox TB_PRICE
  {
    get => this._TB_PRICE;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_PRICE = value;
  }

  internal virtual TextBox TB_SHOPABLE
  {
    get => this._TB_SHOPABLE;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_SHOPABLE = value;
  }

  internal virtual Label Label9
  {
    get => this._Label9;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label9 = value;
  }

  internal virtual Label Label8
  {
    get => this._Label8;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label8 = value;
  }

  internal virtual GroupBox GroupBox1
  {
    get => this._GroupBox1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._GroupBox1 = value;
  }

  internal virtual Label Label21
  {
    get => this._Label21;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label21 = value;
  }

  internal virtual TextBox TB_DST_VALUE3
  {
    get => this._TB_DST_VALUE3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_VALUE3 = value;
  }

  internal virtual Label Label22
  {
    get => this._Label22;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label22 = value;
  }

  internal virtual TextBox TB_DST_EFFECT3
  {
    get => this._TB_DST_EFFECT3;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_EFFECT3 = value;
  }

  internal virtual Label Label19
  {
    get => this._Label19;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label19 = value;
  }

  internal virtual TextBox TB_DST_VALUE2
  {
    get => this._TB_DST_VALUE2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_VALUE2 = value;
  }

  internal virtual Label Label20
  {
    get => this._Label20;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label20 = value;
  }

  internal virtual TextBox TB_DST_EFFECT2
  {
    get => this._TB_DST_EFFECT2;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_EFFECT2 = value;
  }

  internal virtual Label Label18
  {
    get => this._Label18;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label18 = value;
  }

  internal virtual TextBox TB_DST_VALUE1
  {
    get => this._TB_DST_VALUE1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_VALUE1 = value;
  }

  internal virtual Label Label17
  {
    get => this._Label17;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label17 = value;
  }

  internal virtual TextBox TB_DST_EFFECT1
  {
    get => this._TB_DST_EFFECT1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_DST_EFFECT1 = value;
  }

  internal virtual Label Label15
  {
    get => this._Label15;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label15 = value;
  }

  internal virtual TextBox TB_HANDED
  {
    get => this._TB_HANDED;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_HANDED = value;
  }

  internal virtual TextBox TB_ATK_MIN
  {
    get => this._TB_ATK_MIN;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_ATK_MIN = value;
  }

  internal virtual Label Label14
  {
    get => this._Label14;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label14 = value;
  }

  internal virtual TextBox TB_ATK_MAX
  {
    get => this._TB_ATK_MAX;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._TB_ATK_MAX = value;
  }

  internal virtual Label Label6
  {
    get => this._Label6;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label6 = value;
  }

  internal virtual Label Label23
  {
    get => this._Label23;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Label23 = value;
  }

  internal virtual Button Button1
  {
    get => this._Button1;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._Button1 = value;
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

  internal virtual ComboBox CB_ATKSPEED
  {
    get => this._CB_ATKSPEED;
    [MethodImpl(MethodImplOptions.Synchronized)] set => this._CB_ATKSPEED = value;
  }

  private void FrmAddItem_Load(object sender, EventArgs e)
  {
    this.Icon = MyProject.Forms.ItemEditor.Icon;
    this.CB_ITEMTYP.SelectedIndex = 0;
    this.SetDefault(this.CB_ITEMTYP.Text);
  }

  private void SetDefault(string type)
  {
    try
    {
      foreach (Control control in this.GroupBox1.Controls)
      {
        if (Strings.InStr(control.ToString(), "TextBox") != 0)
        {
          string name = control.Name;
          control.Text = Operators.CompareString(name, "TB_ICON", false) == 0 || Operators.CompareString(name, "TB_Name", false) == 0 || Operators.CompareString(name, "TB_Description", false) == 0 ? (string) null : (Operators.CompareString(name, "TB_MAXPACK", false) == 0 || Operators.CompareString(name, "TB_Level", false) == 0 ? "1" : (Operators.CompareString(name, "TB_PRICE", false) != 0 ? (Operators.CompareString(name, "TB_ID", false) != 0 ? (Strings.InStr(type, "Weapon") == 0 ? "=" : (Operators.CompareString(control.Name, "TB_HANDED", false) != 0 ? "=" : "1")) : Conversions.ToString(CItem.GenItemID())) : "4"));
        }
        else if (Strings.InStr(control.ToString(), "ComboBox") != 0)
        {
          string name = control.Name;
          if (Operators.CompareString(name, "CB_GENDER", false) == 0)
            control.Text = "Sexless";
          else if (Operators.CompareString(name, "CB_JOB", false) == 0)
            control.Text = Strings.InStr(type, "Weapon") == 0 ? "=" : "Vagrant";
          else if (Operators.CompareString(name, "CB_ATKSPEED", false) == 0)
            control.Text = "Normal";
        }
      }
    }
    finally
    {
      IEnumerator enumerator;
      if (enumerator is IDisposable)
        (enumerator as IDisposable).Dispose();
    }
  }
}
