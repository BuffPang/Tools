using Microsoft.VisualBasic.CompilerServices;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace Buff_Pang_Editor;

[DesignerGenerated]
public class code_ausgabe : Form
{
  private IContainer components;
  [AccessedThroughProperty("TextBox1")]
  private TextBox _TextBox1;
  [AccessedThroughProperty("Label1")]
  private Label _Label1;

  [DebuggerNonUserCode]
  public code_ausgabe() => this.InitializeComponent();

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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (code_ausgabe));
    this.TextBox1 = new TextBox();
    this.Label1 = new Label();
    this.SuspendLayout();
    this.TextBox1.BackColor = SystemColors.Menu;
    TextBox textBox1_1 = this.TextBox1;
    Point point1 = new Point(5, 27);
    Point point2 = point1;
    textBox1_1.Location = point2;
    this.TextBox1.Multiline = true;
    this.TextBox1.Name = "TextBox1";
    this.TextBox1.ReadOnly = true;
    TextBox textBox1_2 = this.TextBox1;
    Size size1 = new Size(533, 438);
    Size size2 = size1;
    textBox1_2.Size = size2;
    this.TextBox1.TabIndex = 0;
    this.Label1.AutoSize = true;
    Label label1_1 = this.Label1;
    point1 = new Point(1, 9);
    Point point3 = point1;
    label1_1.Location = point3;
    this.Label1.Name = "Label1";
    Label label1_2 = this.Label1;
    size1 = new Size(241, 13);
    Size size3 = size1;
    label1_2.Size = size3;
    this.Label1.TabIndex = 1;
    this.Label1.Text = "Copy this code to \"Files/Rescours/Character.inc\"";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.BackColor = SystemColors.ControlDark;
    size1 = new Size(545, 473);
    this.ClientSize = size1;
    this.Controls.Add((Control) this.Label1);
    this.Controls.Add((Control) this.TextBox1);
    this.FormBorderStyle = FormBorderStyle.Fixed3D;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (code_ausgabe);
    this.Text = "Buff Pang Editor - Code";
    this.ResumeLayout(false);
    this.PerformLayout();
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
}
