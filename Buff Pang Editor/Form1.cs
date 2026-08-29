using Buff_Pang_Editor.My;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace Buff_Pang_Editor;

[DesignerGenerated]
public class Form1 : Form
{
  private IContainer components;
  [AccessedThroughProperty("Button1")]
  private Button _Button1;
  [AccessedThroughProperty("TextBox1")]
  private TextBox _TextBox1;
  [AccessedThroughProperty("Label1")]
  private Label _Label1;
  [AccessedThroughProperty("GroupBox1")]
  private GroupBox _GroupBox1;
  [AccessedThroughProperty("TextBox2")]
  private TextBox _TextBox2;
  [AccessedThroughProperty("CheckBox15")]
  private CheckBox _CheckBox15;
  [AccessedThroughProperty("CheckBox14")]
  private CheckBox _CheckBox14;
  [AccessedThroughProperty("CheckBox13")]
  private CheckBox _CheckBox13;
  [AccessedThroughProperty("CheckBox12")]
  private CheckBox _CheckBox12;
  [AccessedThroughProperty("CheckBox11")]
  private CheckBox _CheckBox11;
  [AccessedThroughProperty("CheckBox10")]
  private CheckBox _CheckBox10;
  [AccessedThroughProperty("CheckBox9")]
  private CheckBox _CheckBox9;
  [AccessedThroughProperty("CheckBox8")]
  private CheckBox _CheckBox8;
  [AccessedThroughProperty("CheckBox7")]
  private CheckBox _CheckBox7;
  [AccessedThroughProperty("CheckBox6")]
  private CheckBox _CheckBox6;
  [AccessedThroughProperty("CheckBox5")]
  private CheckBox _CheckBox5;
  [AccessedThroughProperty("CheckBox4")]
  private CheckBox _CheckBox4;
  [AccessedThroughProperty("CheckBox3")]
  private CheckBox _CheckBox3;
  [AccessedThroughProperty("CheckBox2")]
  private CheckBox _CheckBox2;
  [AccessedThroughProperty("CheckBox1")]
  private CheckBox _CheckBox1;
  [AccessedThroughProperty("TextBox16")]
  private TextBox _TextBox16;
  [AccessedThroughProperty("TextBox15")]
  private TextBox _TextBox15;
  [AccessedThroughProperty("TextBox14")]
  private TextBox _TextBox14;
  [AccessedThroughProperty("TextBox13")]
  private TextBox _TextBox13;
  [AccessedThroughProperty("TextBox12")]
  private TextBox _TextBox12;
  [AccessedThroughProperty("TextBox11")]
  private TextBox _TextBox11;
  [AccessedThroughProperty("TextBox10")]
  private TextBox _TextBox10;
  [AccessedThroughProperty("TextBox9")]
  private TextBox _TextBox9;
  [AccessedThroughProperty("TextBox8")]
  private TextBox _TextBox8;
  [AccessedThroughProperty("TextBox7")]
  private TextBox _TextBox7;
  [AccessedThroughProperty("TextBox6")]
  private TextBox _TextBox6;
  [AccessedThroughProperty("TextBox5")]
  private TextBox _TextBox5;
  [AccessedThroughProperty("TextBox4")]
  private TextBox _TextBox4;
  [AccessedThroughProperty("TextBox3")]
  private TextBox _TextBox3;
  [AccessedThroughProperty("Label3")]
  private Label _Label3;
  [AccessedThroughProperty("Label4")]
  private Label _Label4;
  [AccessedThroughProperty("TextBox17")]
  private TextBox _TextBox17;
  [AccessedThroughProperty("TextBox18")]
  private TextBox _TextBox18;
  [AccessedThroughProperty("Label6")]
  private Label _Label6;
  [AccessedThroughProperty("GroupBox2")]
  private GroupBox _GroupBox2;
  [AccessedThroughProperty("Label2")]
  private Label _Label2;
  [AccessedThroughProperty("Label5")]
  private Label _Label5;
  [AccessedThroughProperty("GroupBox3")]
  private GroupBox _GroupBox3;
  [AccessedThroughProperty("Label7")]
  private Label _Label7;
  [AccessedThroughProperty("Label8")]
  private Label _Label8;

  [DebuggerNonUserCode]
  public Form1()
  {
    this.Load += new EventHandler(this.Form1_Load);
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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (Form1));
    this.Button1 = new Button();
    this.TextBox1 = new TextBox();
    this.Label1 = new Label();
    this.GroupBox1 = new GroupBox();
    this.CheckBox4 = new CheckBox();
    this.CheckBox6 = new CheckBox();
    this.CheckBox2 = new CheckBox();
    this.Label3 = new Label();
    this.TextBox14 = new TextBox();
    this.TextBox11 = new TextBox();
    this.CheckBox10 = new CheckBox();
    this.CheckBox9 = new CheckBox();
    this.TextBox10 = new TextBox();
    this.CheckBox8 = new CheckBox();
    this.CheckBox5 = new CheckBox();
    this.CheckBox3 = new CheckBox();
    this.TextBox8 = new TextBox();
    this.TextBox2 = new TextBox();
    this.CheckBox1 = new CheckBox();
    this.TextBox7 = new TextBox();
    this.TextBox6 = new TextBox();
    this.TextBox3 = new TextBox();
    this.TextBox4 = new TextBox();
    this.TextBox16 = new TextBox();
    this.TextBox15 = new TextBox();
    this.CheckBox15 = new CheckBox();
    this.TextBox13 = new TextBox();
    this.CheckBox14 = new CheckBox();
    this.CheckBox13 = new CheckBox();
    this.TextBox12 = new TextBox();
    this.CheckBox12 = new CheckBox();
    this.CheckBox11 = new CheckBox();
    this.TextBox9 = new TextBox();
    this.CheckBox7 = new CheckBox();
    this.TextBox5 = new TextBox();
    this.Label4 = new Label();
    this.TextBox17 = new TextBox();
    this.TextBox18 = new TextBox();
    this.Label6 = new Label();
    this.GroupBox2 = new GroupBox();
    this.Label2 = new Label();
    this.Label5 = new Label();
    this.GroupBox3 = new GroupBox();
    this.Label7 = new Label();
    this.Label8 = new Label();
    this.GroupBox1.SuspendLayout();
    this.GroupBox2.SuspendLayout();
    this.GroupBox3.SuspendLayout();
    this.SuspendLayout();
    this.Button1.BackColor = Color.Transparent;
    this.Button1.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
    Button button1_1 = this.Button1;
    Point point1 = new Point(10, 317);
    Point point2 = point1;
    button1_1.Location = point2;
    this.Button1.Name = "Button1";
    Button button1_2 = this.Button1;
    Size size1 = new Size(397, 42);
    Size size2 = size1;
    button1_2.Size = size2;
    this.Button1.TabIndex = 0;
    this.Button1.Text = "Generiere Code!";
    this.Button1.UseVisualStyleBackColor = false;
    this.TextBox1.BackColor = SystemColors.Menu;
    TextBox textBox1_1 = this.TextBox1;
    point1 = new Point(12, 25);
    Point point3 = point1;
    textBox1_1.Location = point3;
    this.TextBox1.Name = "TextBox1";
    TextBox textBox1_2 = this.TextBox1;
    size1 = new Size(183, 20);
    Size size3 = size1;
    textBox1_2.Size = size3;
    this.TextBox1.TabIndex = 1;
    this.Label1.AutoSize = true;
    Label label1_1 = this.Label1;
    point1 = new Point(9, 9);
    Point point4 = point1;
    label1_1.Location = point4;
    this.Label1.Name = "Label1";
    Label label1_2 = this.Label1;
    size1 = new Size(147, 13);
    Size size4 = size1;
    label1_2.Size = size4;
    this.Label1.TabIndex = 2;
    this.Label1.Text = "Bufflänge in ms = (t*60*1000):";
    this.GroupBox1.BackColor = Color.Transparent;
    this.GroupBox1.Controls.Add((Control) this.CheckBox4);
    this.GroupBox1.Controls.Add((Control) this.CheckBox6);
    this.GroupBox1.Controls.Add((Control) this.CheckBox2);
    this.GroupBox1.Controls.Add((Control) this.Label3);
    this.GroupBox1.Controls.Add((Control) this.TextBox14);
    this.GroupBox1.Controls.Add((Control) this.TextBox11);
    this.GroupBox1.Controls.Add((Control) this.CheckBox10);
    this.GroupBox1.Controls.Add((Control) this.CheckBox9);
    this.GroupBox1.Controls.Add((Control) this.TextBox10);
    this.GroupBox1.Controls.Add((Control) this.CheckBox8);
    this.GroupBox1.Controls.Add((Control) this.CheckBox5);
    this.GroupBox1.Controls.Add((Control) this.CheckBox3);
    this.GroupBox1.Controls.Add((Control) this.TextBox8);
    this.GroupBox1.Controls.Add((Control) this.TextBox2);
    this.GroupBox1.Controls.Add((Control) this.CheckBox1);
    this.GroupBox1.Controls.Add((Control) this.TextBox7);
    this.GroupBox1.Controls.Add((Control) this.TextBox6);
    this.GroupBox1.Controls.Add((Control) this.TextBox3);
    this.GroupBox1.Controls.Add((Control) this.TextBox4);
    GroupBox groupBox1_1 = this.GroupBox1;
    point1 = new Point(12, 67);
    Point point5 = point1;
    groupBox1_1.Location = point5;
    this.GroupBox1.Name = "GroupBox1";
    GroupBox groupBox1_2 = this.GroupBox1;
    size1 = new Size(183, 244);
    Size size5 = size1;
    groupBox1_2.Size = size5;
    this.GroupBox1.TabIndex = 3;
    this.GroupBox1.TabStop = false;
    this.GroupBox1.Text = "Buffs";
    this.CheckBox4.AutoSize = true;
    CheckBox checkBox4_1 = this.CheckBox4;
    point1 = new Point(9, 173);
    Point point6 = point1;
    checkBox4_1.Location = point6;
    this.CheckBox4.Name = "CheckBox4";
    CheckBox checkBox4_2 = this.CheckBox4;
    size1 = new Size(77, 17);
    Size size6 = size1;
    checkBox4_2.Size = size6;
    this.CheckBox4.TabIndex = 3;
    this.CheckBox4.Text = "Mentalsign";
    this.CheckBox4.UseVisualStyleBackColor = true;
    this.CheckBox6.AutoSize = true;
    CheckBox checkBox6_1 = this.CheckBox6;
    point1 = new Point(9, 58);
    Point point7 = point1;
    checkBox6_1.Location = point7;
    this.CheckBox6.Name = "CheckBox6";
    CheckBox checkBox6_2 = this.CheckBox6;
    size1 = new Size(60, 17);
    Size size7 = size1;
    checkBox6_2.Size = size7;
    this.CheckBox6.TabIndex = 5;
    this.CheckBox6.Text = "Beefup";
    this.CheckBox6.UseVisualStyleBackColor = true;
    this.CheckBox2.AutoSize = true;
    CheckBox checkBox2_1 = this.CheckBox2;
    point1 = new Point(9, (int) sbyte.MaxValue);
    Point point8 = point1;
    checkBox2_1.Location = point8;
    this.CheckBox2.Name = "CheckBox2";
    CheckBox checkBox2_2 = this.CheckBox2;
    size1 = new Size(64 /*0x40*/, 17);
    Size size8 = size1;
    checkBox2_2.Size = size8;
    this.CheckBox2.TabIndex = 1;
    this.CheckBox2.Text = "Heapup";
    this.CheckBox2.UseVisualStyleBackColor = true;
    this.Label3.AutoSize = true;
    Label label3_1 = this.Label3;
    point1 = new Point(119, 16 /*0x10*/);
    Point point9 = point1;
    label3_1.Location = point9;
    this.Label3.Name = "Label3";
    Label label3_2 = this.Label3;
    size1 = new Size(36, 13);
    Size size9 = size1;
    label3_2.Size = size9;
    this.Label3.TabIndex = 16 /*0x10*/;
    this.Label3.Text = "Level:";
    this.TextBox14.BackColor = SystemColors.Menu;
    TextBox textBox14_1 = this.TextBox14;
    point1 = new Point(122, 217);
    Point point10 = point1;
    textBox14_1.Location = point10;
    this.TextBox14.MaxLength = 2;
    this.TextBox14.Name = "TextBox14";
    TextBox textBox14_2 = this.TextBox14;
    size1 = new Size(55, 20);
    Size size10 = size1;
    textBox14_2.Size = size10;
    this.TextBox14.TabIndex = 28;
    this.TextBox14.Text = "20";
    this.TextBox11.BackColor = SystemColors.Menu;
    TextBox textBox11_1 = this.TextBox11;
    point1 = new Point(122, 194);
    Point point11 = point1;
    textBox11_1.Location = point11;
    this.TextBox11.MaxLength = 2;
    this.TextBox11.Name = "TextBox11";
    TextBox textBox11_2 = this.TextBox11;
    size1 = new Size(55, 20);
    Size size11 = size1;
    textBox11_2.Size = size11;
    this.TextBox11.TabIndex = 25;
    this.TextBox11.Text = "20";
    this.CheckBox10.AutoSize = true;
    CheckBox checkBox10_1 = this.CheckBox10;
    point1 = new Point(9, 35);
    Point point12 = point1;
    checkBox10_1.Location = point12;
    this.CheckBox10.Name = "CheckBox10";
    CheckBox checkBox10_2 = this.CheckBox10;
    size1 = new Size(71, 17);
    Size size12 = size1;
    checkBox10_2.Size = size12;
    this.CheckBox10.TabIndex = 9;
    this.CheckBox10.Text = "Accuracy";
    this.CheckBox10.UseVisualStyleBackColor = true;
    this.CheckBox9.AutoSize = true;
    CheckBox checkBox9_1 = this.CheckBox9;
    point1 = new Point(9, 104);
    Point point13 = point1;
    checkBox9_1.Location = point13;
    this.CheckBox9.Name = "CheckBox9";
    CheckBox checkBox9_2 = this.CheckBox9;
    size1 = new Size(72, 17);
    Size size13 = size1;
    checkBox9_2.Size = size13;
    this.CheckBox9.TabIndex = 8;
    this.CheckBox9.Text = "Catsreflex";
    this.CheckBox9.UseVisualStyleBackColor = true;
    this.TextBox10.BackColor = SystemColors.Menu;
    TextBox textBox10_1 = this.TextBox10;
    point1 = new Point(122, 171);
    Point point14 = point1;
    textBox10_1.Location = point14;
    this.TextBox10.MaxLength = 2;
    this.TextBox10.Name = "TextBox10";
    TextBox textBox10_2 = this.TextBox10;
    size1 = new Size(55, 20);
    Size size14 = size1;
    textBox10_2.Size = size14;
    this.TextBox10.TabIndex = 24;
    this.TextBox10.Text = "20";
    this.CheckBox8.AutoSize = true;
    CheckBox checkBox8_1 = this.CheckBox8;
    point1 = new Point(9, 219);
    Point point15 = point1;
    checkBox8_1.Location = point15;
    this.CheckBox8.Name = "CheckBox8";
    CheckBox checkBox8_2 = this.CheckBox8;
    size1 = new Size(74, 17);
    Size size15 = size1;
    checkBox8_2.Size = size15;
    this.CheckBox8.TabIndex = 7;
    this.CheckBox8.Text = "Quickstep";
    this.CheckBox8.UseVisualStyleBackColor = true;
    this.CheckBox5.AutoSize = true;
    CheckBox checkBox5_1 = this.CheckBox5;
    point1 = new Point(9, 150);
    Point point16 = point1;
    checkBox5_1.Location = point16;
    this.CheckBox5.Name = "CheckBox5";
    CheckBox checkBox5_2 = this.CheckBox5;
    size1 = new Size(54, 17);
    Size size16 = size1;
    checkBox5_2.Size = size16;
    this.CheckBox5.TabIndex = 4;
    this.CheckBox5.Text = "Haste";
    this.CheckBox5.UseVisualStyleBackColor = true;
    this.CheckBox3.AutoSize = true;
    CheckBox checkBox3_1 = this.CheckBox3;
    point1 = new Point(9, 81);
    Point point17 = point1;
    checkBox3_1.Location = point17;
    this.CheckBox3.Name = "CheckBox3";
    CheckBox checkBox3_2 = this.CheckBox3;
    size1 = new Size(79, 17);
    Size size17 = size1;
    checkBox3_2.Size = size17;
    this.CheckBox3.TabIndex = 2;
    this.CheckBox3.Text = "Cannonball";
    this.CheckBox3.UseVisualStyleBackColor = true;
    this.TextBox8.BackColor = SystemColors.Menu;
    TextBox textBox8_1 = this.TextBox8;
    point1 = new Point(122, 148);
    Point point18 = point1;
    textBox8_1.Location = point18;
    this.TextBox8.MaxLength = 2;
    this.TextBox8.Name = "TextBox8";
    TextBox textBox8_2 = this.TextBox8;
    size1 = new Size(55, 20);
    Size size18 = size1;
    textBox8_2.Size = size18;
    this.TextBox8.TabIndex = 22;
    this.TextBox8.Text = "20";
    this.TextBox2.BackColor = SystemColors.Menu;
    TextBox textBox2_1 = this.TextBox2;
    point1 = new Point(122, 125);
    Point point19 = point1;
    textBox2_1.Location = point19;
    this.TextBox2.MaxLength = 2;
    this.TextBox2.Name = "TextBox2";
    TextBox textBox2_2 = this.TextBox2;
    size1 = new Size(55, 20);
    Size size19 = size1;
    textBox2_2.Size = size19;
    this.TextBox2.TabIndex = 4;
    this.TextBox2.Text = "20";
    this.CheckBox1.AutoSize = true;
    CheckBox checkBox1_1 = this.CheckBox1;
    point1 = new Point(9, 196);
    Point point20 = point1;
    checkBox1_1.Location = point20;
    this.CheckBox1.Name = "CheckBox1";
    CheckBox checkBox1_2 = this.CheckBox1;
    size1 = new Size(68, 17);
    Size size20 = size1;
    checkBox1_2.Size = size20;
    this.CheckBox1.TabIndex = 0;
    this.CheckBox1.Text = "Patience";
    this.CheckBox1.UseVisualStyleBackColor = true;
    this.TextBox7.BackColor = SystemColors.Menu;
    TextBox textBox7_1 = this.TextBox7;
    point1 = new Point(122, 33);
    Point point21 = point1;
    textBox7_1.Location = point21;
    this.TextBox7.MaxLength = 2;
    this.TextBox7.Name = "TextBox7";
    TextBox textBox7_2 = this.TextBox7;
    size1 = new Size(55, 20);
    Size size21 = size1;
    textBox7_2.Size = size21;
    this.TextBox7.TabIndex = 21;
    this.TextBox7.Text = "20";
    this.TextBox6.BackColor = SystemColors.Menu;
    TextBox textBox6_1 = this.TextBox6;
    point1 = new Point(122, 101);
    Point point22 = point1;
    textBox6_1.Location = point22;
    this.TextBox6.MaxLength = 2;
    this.TextBox6.Name = "TextBox6";
    TextBox textBox6_2 = this.TextBox6;
    size1 = new Size(55, 20);
    Size size22 = size1;
    textBox6_2.Size = size22;
    this.TextBox6.TabIndex = 20;
    this.TextBox6.Text = "20";
    this.TextBox3.BackColor = SystemColors.Menu;
    TextBox textBox3_1 = this.TextBox3;
    point1 = new Point(122, 79);
    Point point23 = point1;
    textBox3_1.Location = point23;
    this.TextBox3.MaxLength = 2;
    this.TextBox3.Name = "TextBox3";
    TextBox textBox3_2 = this.TextBox3;
    size1 = new Size(55, 20);
    Size size23 = size1;
    textBox3_2.Size = size23;
    this.TextBox3.TabIndex = 17;
    this.TextBox3.Text = "20";
    this.TextBox4.BackColor = SystemColors.Menu;
    TextBox textBox4_1 = this.TextBox4;
    point1 = new Point(122, 56);
    Point point24 = point1;
    textBox4_1.Location = point24;
    this.TextBox4.MaxLength = 2;
    this.TextBox4.Name = "TextBox4";
    TextBox textBox4_2 = this.TextBox4;
    size1 = new Size(55, 20);
    Size size24 = size1;
    textBox4_2.Size = size24;
    this.TextBox4.TabIndex = 18;
    this.TextBox4.Text = "20";
    this.TextBox16.BackColor = SystemColors.Menu;
    TextBox textBox16_1 = this.TextBox16;
    point1 = new Point(130, 34);
    Point point25 = point1;
    textBox16_1.Location = point25;
    this.TextBox16.MaxLength = 2;
    this.TextBox16.Name = "TextBox16";
    TextBox textBox16_2 = this.TextBox16;
    size1 = new Size(55, 20);
    Size size25 = size1;
    textBox16_2.Size = size25;
    this.TextBox16.TabIndex = 30;
    this.TextBox16.Text = "20";
    this.TextBox15.BackColor = SystemColors.Menu;
    TextBox textBox15_1 = this.TextBox15;
    point1 = new Point(130, 76);
    Point point26 = point1;
    textBox15_1.Location = point26;
    this.TextBox15.MaxLength = 2;
    this.TextBox15.Name = "TextBox15";
    TextBox textBox15_2 = this.TextBox15;
    size1 = new Size(55, 20);
    Size size26 = size1;
    textBox15_2.Size = size26;
    this.TextBox15.TabIndex = 29;
    this.TextBox15.Text = "10";
    this.CheckBox15.AutoSize = true;
    CheckBox checkBox15_1 = this.CheckBox15;
    point1 = new Point(5, 33);
    Point point27 = point1;
    checkBox15_1.Location = point27;
    this.CheckBox15.Name = "CheckBox15";
    CheckBox checkBox15_2 = this.CheckBox15;
    size1 = new Size(109, 17);
    Size size27 = size1;
    checkBox15_2.Size = size27;
    this.CheckBox15.TabIndex = 14;
    this.CheckBox15.Text = "Geburah Tiphreth";
    this.CheckBox15.UseVisualStyleBackColor = true;
    this.TextBox13.BackColor = SystemColors.Menu;
    TextBox textBox13_1 = this.TextBox13;
    point1 = new Point(130, 99);
    Point point28 = point1;
    textBox13_1.Location = point28;
    this.TextBox13.MaxLength = 2;
    this.TextBox13.Name = "TextBox13";
    TextBox textBox13_2 = this.TextBox13;
    size1 = new Size(55, 20);
    Size size28 = size1;
    textBox13_2.Size = size28;
    this.TextBox13.TabIndex = 27;
    this.TextBox13.Text = "10";
    this.CheckBox14.AutoSize = true;
    CheckBox checkBox14_1 = this.CheckBox14;
    point1 = new Point(5, 79);
    Point point29 = point1;
    checkBox14_1.Location = point29;
    this.CheckBox14.Name = "CheckBox14";
    CheckBox checkBox14_2 = this.CheckBox14;
    size1 = new Size(103, 17);
    Size size29 = size1;
    checkBox14_2.Size = size29;
    this.CheckBox14.TabIndex = 13;
    this.CheckBox14.Text = "Spiriture Fortune";
    this.CheckBox14.UseVisualStyleBackColor = true;
    this.CheckBox13.AutoSize = true;
    CheckBox checkBox13_1 = this.CheckBox13;
    point1 = new Point(5, 56);
    Point point30 = point1;
    checkBox13_1.Location = point30;
    this.CheckBox13.Name = "CheckBox13";
    CheckBox checkBox13_2 = this.CheckBox13;
    size1 = new Size(74, 17);
    Size size30 = size1;
    checkBox13_2.Size = size30;
    this.CheckBox13.TabIndex = 12;
    this.CheckBox13.Text = "Holyguard";
    this.CheckBox13.UseVisualStyleBackColor = true;
    this.TextBox12.BackColor = SystemColors.Menu;
    TextBox textBox12_1 = this.TextBox12;
    point1 = new Point(130, 60);
    Point point31 = point1;
    textBox12_1.Location = point31;
    this.TextBox12.MaxLength = 2;
    this.TextBox12.Name = "TextBox12";
    TextBox textBox12_2 = this.TextBox12;
    size1 = new Size(55, 20);
    Size size31 = size1;
    textBox12_2.Size = size31;
    this.TextBox12.TabIndex = 26;
    this.TextBox12.Text = "20";
    this.CheckBox12.AutoSize = true;
    CheckBox checkBox12_1 = this.CheckBox12;
    point1 = new Point(5, 101);
    Point point32 = point1;
    checkBox12_1.Location = point32;
    this.CheckBox12.Name = "CheckBox12";
    CheckBox checkBox12_2 = this.CheckBox12;
    size1 = new Size(60, 17);
    Size size32 = size1;
    checkBox12_2.Size = size32;
    this.CheckBox12.TabIndex = 11;
    this.CheckBox12.Text = "Protect";
    this.CheckBox12.UseVisualStyleBackColor = true;
    this.CheckBox11.AutoSize = true;
    CheckBox checkBox11_1 = this.CheckBox11;
    point1 = new Point(6, 62);
    Point point33 = point1;
    checkBox11_1.Location = point33;
    this.CheckBox11.Name = "CheckBox11";
    CheckBox checkBox11_2 = this.CheckBox11;
    size1 = new Size(77, 17);
    Size size33 = size1;
    checkBox11_2.Size = size33;
    this.CheckBox11.TabIndex = 10;
    this.CheckBox11.Text = "Prevention";
    this.CheckBox11.UseVisualStyleBackColor = true;
    this.TextBox9.BackColor = SystemColors.Menu;
    TextBox textBox9_1 = this.TextBox9;
    point1 = new Point(130, 53);
    Point point34 = point1;
    textBox9_1.Location = point34;
    this.TextBox9.MaxLength = 2;
    this.TextBox9.Name = "TextBox9";
    TextBox textBox9_2 = this.TextBox9;
    size1 = new Size(55, 20);
    Size size34 = size1;
    textBox9_2.Size = size34;
    this.TextBox9.TabIndex = 23;
    this.TextBox9.Text = "10";
    this.CheckBox7.AutoSize = true;
    CheckBox checkBox7_1 = this.CheckBox7;
    point1 = new Point(6, 36);
    Point point35 = point1;
    checkBox7_1.Location = point35;
    this.CheckBox7.Name = "CheckBox7";
    CheckBox checkBox7_2 = this.CheckBox7;
    size1 = new Size(78, 17);
    Size size35 = size1;
    checkBox7_2.Size = size35;
    this.CheckBox7.TabIndex = 6;
    this.CheckBox7.Text = "Stonehand";
    this.CheckBox7.UseVisualStyleBackColor = true;
    this.TextBox5.BackColor = SystemColors.Menu;
    TextBox textBox5_1 = this.TextBox5;
    point1 = new Point(130, 30);
    Point point36 = point1;
    textBox5_1.Location = point36;
    this.TextBox5.MaxLength = 2;
    this.TextBox5.Name = "TextBox5";
    TextBox textBox5_2 = this.TextBox5;
    size1 = new Size(55, 20);
    Size size36 = size1;
    textBox5_2.Size = size36;
    this.TextBox5.TabIndex = 19;
    this.TextBox5.Text = "10";
    this.Label4.AutoSize = true;
    Label label4_1 = this.Label4;
    point1 = new Point(207, 9);
    Point point37 = point1;
    label4_1.Location = point37;
    this.Label4.Name = "Label4";
    Label label4_2 = this.Label4;
    size1 = new Size(59, 13);
    Size size37 = size1;
    label4_2.Size = size37;
    this.Label4.TabIndex = 31 /*0x1F*/;
    this.Label4.Text = "Min. Level:";
    this.TextBox17.BackColor = SystemColors.Menu;
    TextBox textBox17_1 = this.TextBox17;
    point1 = new Point(209, 25);
    Point point38 = point1;
    textBox17_1.Location = point38;
    this.TextBox17.Name = "TextBox17";
    TextBox textBox17_2 = this.TextBox17;
    size1 = new Size(78, 20);
    Size size38 = size1;
    textBox17_2.Size = size38;
    this.TextBox17.TabIndex = 32 /*0x20*/;
    this.TextBox17.Text = "1";
    this.TextBox18.BackColor = SystemColors.Menu;
    TextBox textBox18_1 = this.TextBox18;
    point1 = new Point(322, 25);
    Point point39 = point1;
    textBox18_1.Location = point39;
    this.TextBox18.Name = "TextBox18";
    TextBox textBox18_2 = this.TextBox18;
    size1 = new Size(78, 20);
    Size size39 = size1;
    textBox18_2.Size = size39;
    this.TextBox18.TabIndex = 34;
    this.TextBox18.Text = "129";
    this.Label6.AutoSize = true;
    Label label6_1 = this.Label6;
    point1 = new Point(319, 9);
    Point point40 = point1;
    label6_1.Location = point40;
    this.Label6.Name = "Label6";
    Label label6_2 = this.Label6;
    size1 = new Size(62, 13);
    Size size40 = size1;
    label6_2.Size = size40;
    this.Label6.TabIndex = 35;
    this.Label6.Text = "Max. Level:";
    this.GroupBox2.Controls.Add((Control) this.Label2);
    this.GroupBox2.Controls.Add((Control) this.CheckBox15);
    this.GroupBox2.Controls.Add((Control) this.CheckBox13);
    this.GroupBox2.Controls.Add((Control) this.CheckBox14);
    this.GroupBox2.Controls.Add((Control) this.TextBox15);
    this.GroupBox2.Controls.Add((Control) this.CheckBox12);
    this.GroupBox2.Controls.Add((Control) this.TextBox13);
    this.GroupBox2.Controls.Add((Control) this.TextBox9);
    this.GroupBox2.Controls.Add((Control) this.TextBox5);
    GroupBox groupBox2_1 = this.GroupBox2;
    point1 = new Point(204, 67);
    Point point41 = point1;
    groupBox2_1.Location = point41;
    this.GroupBox2.Name = "GroupBox2";
    GroupBox groupBox2_2 = this.GroupBox2;
    size1 = new Size(203, 130);
    Size size41 = size1;
    groupBox2_2.Size = size41;
    this.GroupBox2.TabIndex = 36;
    this.GroupBox2.TabStop = false;
    this.GroupBox2.Text = "RM Buffs";
    this.Label2.AutoSize = true;
    Label label2_1 = this.Label2;
    point1 = new Point((int) sbyte.MaxValue, 16 /*0x10*/);
    Point point42 = point1;
    label2_1.Location = point42;
    this.Label2.Name = "Label2";
    Label label2_2 = this.Label2;
    size1 = new Size(36, 13);
    Size size42 = size1;
    label2_2.Size = size42;
    this.Label2.TabIndex = 30;
    this.Label2.Text = "Level:";
    this.Label5.AutoSize = true;
    Label label5_1 = this.Label5;
    point1 = new Point((int) sbyte.MaxValue, 18);
    Point point43 = point1;
    label5_1.Location = point43;
    this.Label5.Name = "Label5";
    Label label5_2 = this.Label5;
    size1 = new Size(36, 13);
    Size size43 = size1;
    label5_2.Size = size43;
    this.Label5.TabIndex = 30;
    this.Label5.Text = "Level:";
    this.GroupBox3.Controls.Add((Control) this.TextBox16);
    this.GroupBox3.Controls.Add((Control) this.Label5);
    this.GroupBox3.Controls.Add((Control) this.CheckBox7);
    this.GroupBox3.Controls.Add((Control) this.CheckBox11);
    this.GroupBox3.Controls.Add((Control) this.TextBox12);
    GroupBox groupBox3_1 = this.GroupBox3;
    point1 = new Point(204, 215);
    Point point44 = point1;
    groupBox3_1.Location = point44;
    this.GroupBox3.Name = "GroupBox3";
    GroupBox groupBox3_2 = this.GroupBox3;
    size1 = new Size(203, 96 /*0x60*/);
    Size size44 = size1;
    groupBox3_2.Size = size44;
    this.GroupBox3.TabIndex = 37;
    this.GroupBox3.TabStop = false;
    this.GroupBox3.Text = "Andere";
    this.Label7.AutoSize = true;
    this.Label7.Font = new Font("Microsoft Sans Serif", 11.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
    Label label7_1 = this.Label7;
    point1 = new Point(297, 25);
    Point point45 = point1;
    label7_1.Location = point45;
    this.Label7.Name = "Label7";
    Label label7_2 = this.Label7;
    size1 = new Size(14, 18);
    Size size45 = size1;
    label7_2.Size = size45;
    this.Label7.TabIndex = 38;
    this.Label7.Text = "-";
    this.Label8.AutoSize = true;
    this.Label8.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    Label label8_1 = this.Label8;
    point1 = new Point(355, 302);
    Point point46 = point1;
    label8_1.Location = point46;
    this.Label8.Name = "Label8";
    Label label8_2 = this.Label8;
    size1 = new Size(52, 12);
    Size size46 = size1;
    label8_2.Size = size46;
    this.Label8.TabIndex = 39;
    this.Label8.Text = "(c) by Code";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.BackColor = SystemColors.ControlDark;
    size1 = new Size(412, 363);
    this.ClientSize = size1;
    this.Controls.Add((Control) this.Label8);
    this.Controls.Add((Control) this.Label7);
    this.Controls.Add((Control) this.GroupBox3);
    this.Controls.Add((Control) this.GroupBox2);
    this.Controls.Add((Control) this.Label6);
    this.Controls.Add((Control) this.TextBox18);
    this.Controls.Add((Control) this.TextBox17);
    this.Controls.Add((Control) this.Label4);
    this.Controls.Add((Control) this.GroupBox1);
    this.Controls.Add((Control) this.Label1);
    this.Controls.Add((Control) this.TextBox1);
    this.Controls.Add((Control) this.Button1);
    this.FormBorderStyle = FormBorderStyle.Fixed3D;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (Form1);
    this.Text = "Buff Pang Editor";
    this.GroupBox1.ResumeLayout(false);
    this.GroupBox1.PerformLayout();
    this.GroupBox2.ResumeLayout(false);
    this.GroupBox2.PerformLayout();
    this.GroupBox3.ResumeLayout(false);
    this.GroupBox3.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  internal virtual Button Button1
  {
    [DebuggerNonUserCode] get => this._Button1;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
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

  internal virtual TextBox TextBox1
  {
    [DebuggerNonUserCode] get => this._TextBox1;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox1 = value;
  }

  internal virtual Label Label1
  {
    [DebuggerNonUserCode] get => this._Label1;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label1 = value;
  }

  internal virtual GroupBox GroupBox1
  {
    [DebuggerNonUserCode] get => this._GroupBox1;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._GroupBox1 = value;
    }
  }

  internal virtual TextBox TextBox2
  {
    [DebuggerNonUserCode] get => this._TextBox2;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox2 = value;
  }

  internal virtual CheckBox CheckBox15
  {
    [DebuggerNonUserCode] get => this._CheckBox15;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox15 = value;
    }
  }

  internal virtual CheckBox CheckBox14
  {
    [DebuggerNonUserCode] get => this._CheckBox14;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox14 = value;
    }
  }

  internal virtual CheckBox CheckBox13
  {
    [DebuggerNonUserCode] get => this._CheckBox13;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox13 = value;
    }
  }

  internal virtual CheckBox CheckBox12
  {
    [DebuggerNonUserCode] get => this._CheckBox12;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox12 = value;
    }
  }

  internal virtual CheckBox CheckBox11
  {
    [DebuggerNonUserCode] get => this._CheckBox11;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox11 = value;
    }
  }

  internal virtual CheckBox CheckBox10
  {
    [DebuggerNonUserCode] get => this._CheckBox10;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox10 = value;
    }
  }

  internal virtual CheckBox CheckBox9
  {
    [DebuggerNonUserCode] get => this._CheckBox9;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox9 = value;
    }
  }

  internal virtual CheckBox CheckBox8
  {
    [DebuggerNonUserCode] get => this._CheckBox8;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox8 = value;
    }
  }

  internal virtual CheckBox CheckBox7
  {
    [DebuggerNonUserCode] get => this._CheckBox7;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox7 = value;
    }
  }

  internal virtual CheckBox CheckBox6
  {
    [DebuggerNonUserCode] get => this._CheckBox6;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox6 = value;
    }
  }

  internal virtual CheckBox CheckBox5
  {
    [DebuggerNonUserCode] get => this._CheckBox5;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox5 = value;
    }
  }

  internal virtual CheckBox CheckBox4
  {
    [DebuggerNonUserCode] get => this._CheckBox4;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox4 = value;
    }
  }

  internal virtual CheckBox CheckBox3
  {
    [DebuggerNonUserCode] get => this._CheckBox3;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox3 = value;
    }
  }

  internal virtual CheckBox CheckBox2
  {
    [DebuggerNonUserCode] get => this._CheckBox2;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox2 = value;
    }
  }

  internal virtual CheckBox CheckBox1
  {
    [DebuggerNonUserCode] get => this._CheckBox1;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._CheckBox1 = value;
    }
  }

  internal virtual TextBox TextBox16
  {
    [DebuggerNonUserCode] get => this._TextBox16;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox16 = value;
    }
  }

  internal virtual TextBox TextBox15
  {
    [DebuggerNonUserCode] get => this._TextBox15;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox15 = value;
    }
  }

  internal virtual TextBox TextBox14
  {
    [DebuggerNonUserCode] get => this._TextBox14;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox14 = value;
    }
  }

  internal virtual TextBox TextBox13
  {
    [DebuggerNonUserCode] get => this._TextBox13;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox13 = value;
    }
  }

  internal virtual TextBox TextBox12
  {
    [DebuggerNonUserCode] get => this._TextBox12;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox12 = value;
    }
  }

  internal virtual TextBox TextBox11
  {
    [DebuggerNonUserCode] get => this._TextBox11;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox11 = value;
    }
  }

  internal virtual TextBox TextBox10
  {
    [DebuggerNonUserCode] get => this._TextBox10;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox10 = value;
    }
  }

  internal virtual TextBox TextBox9
  {
    [DebuggerNonUserCode] get => this._TextBox9;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox9 = value;
  }

  internal virtual TextBox TextBox8
  {
    [DebuggerNonUserCode] get => this._TextBox8;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox8 = value;
  }

  internal virtual TextBox TextBox7
  {
    [DebuggerNonUserCode] get => this._TextBox7;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox7 = value;
  }

  internal virtual TextBox TextBox6
  {
    [DebuggerNonUserCode] get => this._TextBox6;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox6 = value;
  }

  internal virtual TextBox TextBox5
  {
    [DebuggerNonUserCode] get => this._TextBox5;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox5 = value;
  }

  internal virtual TextBox TextBox4
  {
    [DebuggerNonUserCode] get => this._TextBox4;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox4 = value;
  }

  internal virtual TextBox TextBox3
  {
    [DebuggerNonUserCode] get => this._TextBox3;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._TextBox3 = value;
  }

  internal virtual Label Label3
  {
    [DebuggerNonUserCode] get => this._Label3;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label3 = value;
  }

  internal virtual Label Label4
  {
    [DebuggerNonUserCode] get => this._Label4;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label4 = value;
  }

  internal virtual TextBox TextBox17
  {
    [DebuggerNonUserCode] get => this._TextBox17;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox17 = value;
    }
  }

  internal virtual TextBox TextBox18
  {
    [DebuggerNonUserCode] get => this._TextBox18;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._TextBox18 = value;
    }
  }

  internal virtual Label Label6
  {
    [DebuggerNonUserCode] get => this._Label6;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label6 = value;
  }

  internal virtual GroupBox GroupBox2
  {
    [DebuggerNonUserCode] get => this._GroupBox2;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._GroupBox2 = value;
    }
  }

  internal virtual Label Label2
  {
    [DebuggerNonUserCode] get => this._Label2;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label2 = value;
  }

  internal virtual Label Label5
  {
    [DebuggerNonUserCode] get => this._Label5;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label5 = value;
  }

  internal virtual GroupBox GroupBox3
  {
    [DebuggerNonUserCode] get => this._GroupBox3;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
    {
      this._GroupBox3 = value;
    }
  }

  internal virtual Label Label7
  {
    [DebuggerNonUserCode] get => this._Label7;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label7 = value;
  }

  internal virtual Label Label8
  {
    [DebuggerNonUserCode] get => this._Label8;
    [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label8 = value;
  }

  private void Button1_Click(object sender, EventArgs e)
  {
    MyProject.Forms.code_ausgabe.TextBox1.Text = "MaFl_Helper_ver12\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "{\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\tsetting\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "  {\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\tAddMenu( MMI_DIALOG );\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\tAddMenu( MMI_NPC_BUFF );\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "//\t\t( SKILL ID, 스킬레벨, 가능한 플레이어 최소, 최대 레벨, 지속시간(ms) )\r\n";
    if (this.CheckBox1.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_HEAL_PATIENCE, {this.TextBox11.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox2.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_HEAPUP, {this.TextBox2.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox3.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_CANNONBALL, {this.TextBox3.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox4.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_MENTALSIGN, {this.TextBox10.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox5.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_HASTE, {this.TextBox8.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox6.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_BEEFUP, {this.TextBox4.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox7.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_STONEHAND, {this.TextBox16.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox8.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_QUICKSTEP, {this.TextBox14.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox9.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_CATSREFLEX, {this.TextBox6.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox10.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_CHEER_ACCURACY, {this.TextBox7.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox11.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_ASS_HEAL_PREVENTION {this.TextBox12.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox12.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_RIN_SUP_PROTECT {this.TextBox13.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox13.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_RIN_SUP_HOLYGUARD {this.TextBox9.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox14.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_RIN_SUP_SPIRITUREFORTUNE {this.TextBox15.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    if (this.CheckBox15.Checked)
      MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text} \t\tSetBuffSkill( SI_RIN_SQU_GEBURAHIPHRETH {this.TextBox5.Text}, {this.TextBox17.Text}, {this.TextBox18.Text}, {this.TextBox1.Text} );\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\tSetImage\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\t(\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\t\t IDS_CHARACTER_INC_000703\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\t );\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text = $"{MyProject.Forms.code_ausgabe.TextBox1.Text}\t\t m_szDialog= {this.Label5.Text}\"MaFl_Helper.txt\";\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "   }\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "                SetName\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t(\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t\tIDS_CHARACTER_INC_000704\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "\t );\r\n";
    MyProject.Forms.code_ausgabe.TextBox1.Text += "}\r\n";
    MyProject.Forms.code_ausgabe.Show();
  }

  private void Form1_Load(object sender, EventArgs e)
  {
  }
}
