using SearchableControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

#nullable disable
namespace dyoWriterGUI;

public class frmDyoManager : Form
{
  private IContainer components;
  private MenuStrip mnuDyoManager;
  private ToolStripMenuItem fileToolStripMenuItem;
  private ToolStripMenuItem openToolStripMenuItem;
  private ToolStripMenuItem saveToolStripMenuItem;
  private GroupBox grpDyoManager;
  private OpenFileDialog dyoOpenDialog;
  private SaveFileDialog dyoSaveDialog;
  private ToolStripMenuItem aboutToolStripMenuItem;
  private SearchableRichTextBox txtDyoMain;

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmDyoManager));
    this.mnuDyoManager = new MenuStrip();
    this.fileToolStripMenuItem = new ToolStripMenuItem();
    this.openToolStripMenuItem = new ToolStripMenuItem();
    this.saveToolStripMenuItem = new ToolStripMenuItem();
    this.aboutToolStripMenuItem = new ToolStripMenuItem();
    this.grpDyoManager = new GroupBox();
    this.txtDyoMain = new SearchableRichTextBox();
    this.dyoOpenDialog = new OpenFileDialog();
    this.dyoSaveDialog = new SaveFileDialog();
    this.mnuDyoManager.SuspendLayout();
    this.grpDyoManager.SuspendLayout();
    this.SuspendLayout();
    this.mnuDyoManager.Items.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.fileToolStripMenuItem,
      (ToolStripItem) this.aboutToolStripMenuItem
    });
    this.mnuDyoManager.Location = new Point(0, 0);
    this.mnuDyoManager.Name = "mnuDyoManager";
    this.mnuDyoManager.Size = new Size(624, 24);
    this.mnuDyoManager.TabIndex = 0;
    this.mnuDyoManager.Text = "menuStrip1";
    this.fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.openToolStripMenuItem,
      (ToolStripItem) this.saveToolStripMenuItem
    });
    this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
    this.fileToolStripMenuItem.Size = new Size(37, 20);
    this.fileToolStripMenuItem.Text = "File";
    this.openToolStripMenuItem.Name = "openToolStripMenuItem";
    this.openToolStripMenuItem.Size = new Size(112 /*0x70*/, 22);
    this.openToolStripMenuItem.Text = "Open...";
    this.openToolStripMenuItem.Click += new EventHandler(this.openToolStripMenuItem_Click);
    this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
    this.saveToolStripMenuItem.Size = new Size(112 /*0x70*/, 22);
    this.saveToolStripMenuItem.Text = "Save...";
    this.saveToolStripMenuItem.Click += new EventHandler(this.saveToolStripMenuItem_Click);
    this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
    this.aboutToolStripMenuItem.Size = new Size(52, 20);
    this.aboutToolStripMenuItem.Text = "About";
    this.aboutToolStripMenuItem.Click += new EventHandler(this.aboutToolStripMenuItem_Click);
    this.grpDyoManager.Controls.Add((Control) this.txtDyoMain);
    this.grpDyoManager.Location = new Point(12, 27);
    this.grpDyoManager.Name = "grpDyoManager";
    this.grpDyoManager.Size = new Size(600, 403);
    this.grpDyoManager.TabIndex = 1;
    this.grpDyoManager.TabStop = false;
    this.grpDyoManager.Text = "Output";
    this.txtDyoMain.Location = new Point(6, 19);
    this.txtDyoMain.Name = "txtDyoMain";
    this.txtDyoMain.Size = new Size(588, 378);
    this.txtDyoMain.TabIndex = 2;
    this.txtDyoMain.Text = "";
    this.dyoOpenDialog.Filter = "DYO files|*.dyo";
    this.dyoSaveDialog.Filter = "DYO file|*.dyo";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(624, 442);
    this.Controls.Add((Control) this.grpDyoManager);
    this.Controls.Add((Control) this.mnuDyoManager);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MainMenuStrip = this.mnuDyoManager;
    this.MaximizeBox = false;
    this.Name = nameof (frmDyoManager);
    this.Text = "dyoManager by SpikensbroR";
    this.mnuDyoManager.ResumeLayout(false);
    this.mnuDyoManager.PerformLayout();
    this.grpDyoManager.ResumeLayout(false);
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public frmDyoManager() => this.InitializeComponent();

  private void openToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.dyoOpenDialog.ShowDialog() != DialogResult.OK)
      return;
    this.txtDyoMain.Text = "";
    BinaryReader bR = new BinaryReader((Stream) File.OpenRead(this.dyoOpenDialog.FileName));
    List<frmDyoManager.gObject> gObjectList = new List<frmDyoManager.gObject>();
    List<frmDyoManager.gMover> gMoverList = new List<frmDyoManager.gMover>();
    List<frmDyoManager.gCommon> gCommonList = new List<frmDyoManager.gCommon>();
    while (true)
    {
      int objectType = bR.ReadInt32();
      if (objectType != -1)
      {
        switch (objectType)
        {
          case 0:
          case 4:
          case 6:
            gObjectList.Add(this.readGObject(bR, objectType));
            continue;
          case 2:
            frmDyoManager.gCommon gCommon = this.readGCommon(bR, objectType);
            gCommonList.Add(gCommon);
            switch (gCommon.unknownCondition)
            {
              case 2147483648 /*0x80000000*/:
                bR.ReadBytes(432);
                continue;
              case 2415919104 /*0x90000000*/:
                bR.ReadBytes(88);
                bR.ReadBytes(280);
                continue;
              default:
                bR.ReadBytes(392);
                continue;
            }
          case 5:
            gMoverList.Add(this.readGMover(bR, objectType));
            continue;
          default:
            continue;
        }
      }
      else
        break;
    }
    StringWriter stringWriter = new StringWriter();
    frmDyoManager.gObject[] array1 = gObjectList.ToArray();
    frmDyoManager.gMover[] array2 = gMoverList.ToArray();
    frmDyoManager.gCommon[] array3 = gCommonList.ToArray();
    for (int index = 0; index < array2.Length; ++index)
    {
      stringWriter.WriteLine(array2[index].objectType.ToString());
      stringWriter.WriteLine(array2[index].Angle.ToString());
      stringWriter.WriteLine(array2[index].AxisRotation.X.ToString());
      stringWriter.WriteLine(array2[index].AxisRotation.Y.ToString());
      stringWriter.WriteLine(array2[index].AxisRotation.Z.ToString());
      stringWriter.WriteLine((array2[index].Position.X * 4f).ToString());
      stringWriter.WriteLine(array2[index].Position.Y.ToString());
      stringWriter.WriteLine((array2[index].Position.Z * 4f).ToString());
      stringWriter.WriteLine(array2[index].Scale.X.ToString());
      stringWriter.WriteLine(array2[index].Scale.Y.ToString());
      stringWriter.WriteLine(array2[index].Scale.Z.ToString());
      stringWriter.WriteLine(array2[index].SetAI.ToString());
      stringWriter.WriteLine(array2[index].ObjectID.ToString());
      stringWriter.WriteLine(array2[index].Unknown1.ToString());
      stringWriter.WriteLine(array2[index].AI.ToString());
      stringWriter.WriteLine(array2[index].Unknown2.ToString());
      stringWriter.WriteLine(array2[index].Name);
      stringWriter.WriteLine(array2[index].Unknown5.ToString());
      stringWriter.WriteLine(array2[index].Unknown6.ToString());
      stringWriter.WriteLine("----------");
    }
    for (int index = 0; index < array1.Length; ++index)
    {
      stringWriter.WriteLine(array1[index].objectType.ToString());
      stringWriter.WriteLine(array1[index].Angle.ToString());
      stringWriter.WriteLine(array1[index].AxisRotation.X.ToString());
      stringWriter.WriteLine(array1[index].AxisRotation.Y.ToString());
      stringWriter.WriteLine(array1[index].AxisRotation.Z.ToString());
      stringWriter.WriteLine((array1[index].Position.X * 4f).ToString());
      stringWriter.WriteLine(array1[index].Position.Y.ToString());
      stringWriter.WriteLine((array1[index].Position.Z * 4f).ToString());
      stringWriter.WriteLine(array1[index].Scale.X.ToString());
      stringWriter.WriteLine(array1[index].Scale.Y.ToString());
      stringWriter.WriteLine(array1[index].Scale.Z.ToString());
      stringWriter.WriteLine(array1[index].SetAI.ToString());
      stringWriter.WriteLine(array1[index].ObjectID.ToString());
      stringWriter.WriteLine(array1[index].Unknown1.ToString());
      stringWriter.WriteLine(array1[index].AI.ToString());
      stringWriter.WriteLine(array1[index].Unknown2.ToString());
      stringWriter.WriteLine("----------");
    }
    for (int index = 0; index < array3.Length; ++index)
    {
      stringWriter.WriteLine(array3[index].objectType.ToString());
      stringWriter.WriteLine(array3[index].Angle.ToString());
      stringWriter.WriteLine(array3[index].AxisRotation.X.ToString());
      stringWriter.WriteLine(array3[index].AxisRotation.Y.ToString());
      stringWriter.WriteLine(array3[index].AxisRotation.Z.ToString());
      stringWriter.WriteLine((array3[index].Position.X * 4f).ToString());
      stringWriter.WriteLine(array3[index].Position.Y.ToString());
      stringWriter.WriteLine((array3[index].Position.Z * 4f).ToString());
      stringWriter.WriteLine(array3[index].Scale.X.ToString());
      stringWriter.WriteLine(array3[index].Scale.Y.ToString());
      stringWriter.WriteLine(array3[index].Scale.Z.ToString());
      stringWriter.WriteLine(array3[index].SetAI.ToString());
      stringWriter.WriteLine(array3[index].ObjectID.ToString());
      stringWriter.WriteLine(array3[index].Unknown1.ToString());
      stringWriter.WriteLine(array3[index].AI.ToString());
      stringWriter.WriteLine(array3[index].Unknown2.ToString());
      stringWriter.WriteLine(array3[index].unknownCondition.ToString());
      stringWriter.WriteLine("----------");
    }
    stringWriter.WriteLine("-1");
    this.txtDyoMain.Text = stringWriter.ToString();
    bR.Close();
  }

  public frmDyoManager.gObject readGObject(BinaryReader bR, int objectType)
  {
    return new frmDyoManager.gObject()
    {
      objectType = objectType,
      Angle = bR.ReadSingle(),
      AxisRotation = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      Position = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      Scale = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      SetAI = bR.ReadInt32(),
      ObjectID = bR.ReadInt32(),
      Unknown1 = bR.ReadInt32(),
      AI = bR.ReadInt32(),
      Unknown2 = bR.ReadInt32()
    };
  }

  public frmDyoManager.gMover readGMover(BinaryReader bR, int objectType)
  {
    frmDyoManager.gMover gMover = new frmDyoManager.gMover();
    gMover.objectType = objectType;
    gMover.Angle = bR.ReadSingle();
    gMover.AxisRotation.X = bR.ReadSingle();
    gMover.AxisRotation.Y = bR.ReadSingle();
    gMover.AxisRotation.Z = bR.ReadSingle();
    gMover.Position.X = bR.ReadSingle();
    gMover.Position.Y = bR.ReadSingle();
    gMover.Position.Z = bR.ReadSingle();
    gMover.Scale.X = bR.ReadSingle();
    gMover.Scale.Y = bR.ReadSingle();
    gMover.Scale.Z = bR.ReadSingle();
    gMover.SetAI = bR.ReadInt32();
    gMover.ObjectID = bR.ReadInt32();
    gMover.Unknown1 = bR.ReadInt32();
    gMover.AI = bR.ReadInt32();
    gMover.Unknown2 = bR.ReadInt32();
    bR.ReadBytes(64 /*0x40*/);
    bR.ReadBytes(32 /*0x20*/);
    string str1 = Encoding.Default.GetString(bR.ReadBytes(32 /*0x20*/));
    string str2 = str1.Substring(0, str1.IndexOf(char.MinValue));
    gMover.Name = str2;
    gMover.Unknown5 = bR.ReadInt32();
    gMover.Unknown6 = bR.ReadInt32();
    return gMover;
  }

  public frmDyoManager.gCommon readGCommon(BinaryReader bR, int objectType)
  {
    return new frmDyoManager.gCommon()
    {
      objectType = objectType,
      Angle = bR.ReadSingle(),
      AxisRotation = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      Position = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      Scale = {
        X = bR.ReadSingle(),
        Y = bR.ReadSingle(),
        Z = bR.ReadSingle()
      },
      SetAI = bR.ReadInt32(),
      ObjectID = bR.ReadInt32(),
      Unknown1 = bR.ReadInt32(),
      AI = bR.ReadInt32(),
      Unknown2 = bR.ReadInt32(),
      unknownCondition = bR.ReadUInt32()
    };
  }

  private void saveToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.dyoSaveDialog.ShowDialog() != DialogResult.OK)
      return;
    BinaryWriter binaryWriter = new BinaryWriter((Stream) File.Create(this.dyoSaveDialog.FileName));
    StringReader tR = new StringReader(this.txtDyoMain.Text);
    List<frmDyoManager.rMover> rMoverList = new List<frmDyoManager.rMover>();
    List<frmDyoManager.gObject> gObjectList = new List<frmDyoManager.gObject>();
    List<frmDyoManager.gCommon> gCommonList = new List<frmDyoManager.gCommon>();
    while (true)
    {
      int objectType = int.Parse(tR.ReadLine());
      switch (objectType)
      {
        case -1:
          goto label_8;
        case 0:
        case 4:
        case 6:
          gObjectList.Add(this.getTextObject(tR, objectType));
          break;
        case 2:
          gCommonList.Add(this.getTextCommon(tR, objectType));
          break;
        case 5:
          rMoverList.Add(this.getTextMover(tR, objectType));
          break;
      }
      tR.ReadLine();
    }
label_8:
    frmDyoManager.gObject[] array1 = gObjectList.ToArray();
    frmDyoManager.rMover[] array2 = rMoverList.ToArray();
    frmDyoManager.gCommon[] array3 = gCommonList.ToArray();
    for (int index = 0; index < array1.Length; ++index)
    {
      binaryWriter.Write(array1[index].objectType);
      binaryWriter.Write(array1[index].Angle);
      binaryWriter.Write(array1[index].AxisRotation.X);
      binaryWriter.Write(array1[index].AxisRotation.Y);
      binaryWriter.Write(array1[index].AxisRotation.Z);
      binaryWriter.Write(array1[index].Position.X / 4f);
      binaryWriter.Write(array1[index].Position.Y);
      binaryWriter.Write(array1[index].Position.Z / 4f);
      binaryWriter.Write(array1[index].Scale.X);
      binaryWriter.Write(array1[index].Scale.Y);
      binaryWriter.Write(array1[index].Scale.Z);
      binaryWriter.Write(array1[index].SetAI);
      binaryWriter.Write(array1[index].ObjectID);
      binaryWriter.Write(array1[index].Unknown1);
      binaryWriter.Write(array1[index].AI);
      binaryWriter.Write(array1[index].Unknown2);
    }
    for (int index = 0; index < array2.Length; ++index)
    {
      binaryWriter.Write(array2[index].objectType);
      binaryWriter.Write(array2[index].Angle);
      binaryWriter.Write(array2[index].AxisRotation.X);
      binaryWriter.Write(array2[index].AxisRotation.Y);
      binaryWriter.Write(array2[index].AxisRotation.Z);
      binaryWriter.Write(array2[index].Position.X / 4f);
      binaryWriter.Write(array2[index].Position.Y);
      binaryWriter.Write(array2[index].Position.Z / 4f);
      binaryWriter.Write(array2[index].Scale.X);
      binaryWriter.Write(array2[index].Scale.Y);
      binaryWriter.Write(array2[index].Scale.Z);
      binaryWriter.Write(array2[index].SetAI);
      binaryWriter.Write(array2[index].ObjectID);
      binaryWriter.Write(array2[index].Unknown1);
      binaryWriter.Write(array2[index].AI);
      binaryWriter.Write(array2[index].Unknown2);
      binaryWriter.Write(array2[index].Unknown3);
      binaryWriter.Write(array2[index].Unknown4);
      binaryWriter.Write(array2[index].Name);
      binaryWriter.Write(array2[index].Unknown5);
      binaryWriter.Write(array2[index].Unknown6);
    }
    for (int index = 0; index < array3.Length; ++index)
    {
      binaryWriter.Write(array3[index].objectType);
      binaryWriter.Write(array3[index].Angle);
      binaryWriter.Write(array3[index].AxisRotation.X);
      binaryWriter.Write(array3[index].AxisRotation.Y);
      binaryWriter.Write(array3[index].AxisRotation.Z);
      binaryWriter.Write(array3[index].Position.X / 4f);
      binaryWriter.Write(array3[index].Position.Y);
      binaryWriter.Write(array3[index].Position.Z / 4f);
      binaryWriter.Write(array3[index].Scale.X);
      binaryWriter.Write(array3[index].Scale.Y);
      binaryWriter.Write(array3[index].Scale.Z);
      binaryWriter.Write(array3[index].SetAI);
      binaryWriter.Write(array3[index].ObjectID);
      binaryWriter.Write(array3[index].Unknown1);
      binaryWriter.Write(array3[index].AI);
      binaryWriter.Write(array3[index].Unknown2);
      binaryWriter.Write(array3[index].unknownCondition);
      binaryWriter.Write(array3[index].unknownByte);
      if (array3[index].unknownByte2 != null)
        binaryWriter.Write(array3[index].unknownByte2);
    }
    binaryWriter.Write(-1);
    binaryWriter.Close();
    tR.Close();
  }

  public frmDyoManager.rMover getTextMover(StringReader tR, int objectType)
  {
    frmDyoManager.rMover textMover = new frmDyoManager.rMover();
    textMover.objectType = objectType;
    textMover.Angle = float.Parse(tR.ReadLine());
    textMover.AxisRotation.X = float.Parse(tR.ReadLine());
    textMover.AxisRotation.Y = float.Parse(tR.ReadLine());
    textMover.AxisRotation.Z = float.Parse(tR.ReadLine());
    textMover.Position.X = float.Parse(tR.ReadLine());
    textMover.Position.Y = float.Parse(tR.ReadLine());
    textMover.Position.Z = float.Parse(tR.ReadLine());
    textMover.Scale.X = float.Parse(tR.ReadLine());
    textMover.Scale.Y = float.Parse(tR.ReadLine());
    textMover.Scale.Z = float.Parse(tR.ReadLine());
    textMover.SetAI = int.Parse(tR.ReadLine());
    textMover.ObjectID = int.Parse(tR.ReadLine());
    textMover.Unknown1 = int.Parse(tR.ReadLine());
    textMover.AI = int.Parse(tR.ReadLine());
    textMover.Unknown2 = int.Parse(tR.ReadLine());
    byte[] numArray1 = new byte[64 /*0x40*/];
    for (int index = 0; index < numArray1.Length; ++index)
      numArray1[index] = (byte) 0;
    textMover.Unknown3 = numArray1;
    byte[] numArray2 = new byte[32 /*0x20*/];
    for (int index = 0; index < numArray2.Length; ++index)
      numArray2[index] = (byte) 0;
    textMover.Unknown4 = numArray2;
    byte[] bytes = Encoding.Default.GetBytes(tR.ReadLine());
    byte[] numArray3 = new byte[32 /*0x20*/];
    for (int index = 0; index < numArray3.Length; ++index)
      numArray3[index] = (byte) 0;
    for (int index = 0; index < bytes.Length; ++index)
      numArray3[index] = bytes[index];
    textMover.Name = numArray3;
    textMover.Unknown5 = int.Parse(tR.ReadLine());
    textMover.Unknown6 = int.Parse(tR.ReadLine());
    return textMover;
  }

  public frmDyoManager.gObject getTextObject(StringReader tR, int objectType)
  {
    return new frmDyoManager.gObject()
    {
      objectType = objectType,
      Angle = float.Parse(tR.ReadLine()),
      AxisRotation = {
        X = float.Parse(tR.ReadLine()),
        Y = float.Parse(tR.ReadLine()),
        Z = float.Parse(tR.ReadLine())
      },
      Position = {
        X = float.Parse(tR.ReadLine()),
        Y = float.Parse(tR.ReadLine()),
        Z = float.Parse(tR.ReadLine())
      },
      Scale = {
        X = float.Parse(tR.ReadLine()),
        Y = float.Parse(tR.ReadLine()),
        Z = float.Parse(tR.ReadLine())
      },
      SetAI = int.Parse(tR.ReadLine()),
      ObjectID = int.Parse(tR.ReadLine()),
      Unknown1 = int.Parse(tR.ReadLine()),
      AI = int.Parse(tR.ReadLine()),
      Unknown2 = int.Parse(tR.ReadLine())
    };
  }

  public frmDyoManager.gCommon getTextCommon(StringReader tR, int objectType)
  {
    frmDyoManager.gCommon textCommon = new frmDyoManager.gCommon();
    textCommon.objectType = objectType;
    textCommon.Angle = float.Parse(tR.ReadLine());
    textCommon.AxisRotation.X = float.Parse(tR.ReadLine());
    textCommon.AxisRotation.Y = float.Parse(tR.ReadLine());
    textCommon.AxisRotation.Z = float.Parse(tR.ReadLine());
    textCommon.Position.X = float.Parse(tR.ReadLine());
    textCommon.Position.Y = float.Parse(tR.ReadLine());
    textCommon.Position.Z = float.Parse(tR.ReadLine());
    textCommon.Scale.X = float.Parse(tR.ReadLine());
    textCommon.Scale.Y = float.Parse(tR.ReadLine());
    textCommon.Scale.Z = float.Parse(tR.ReadLine());
    textCommon.SetAI = int.Parse(tR.ReadLine());
    textCommon.ObjectID = int.Parse(tR.ReadLine());
    textCommon.Unknown1 = int.Parse(tR.ReadLine());
    textCommon.AI = int.Parse(tR.ReadLine());
    textCommon.Unknown2 = int.Parse(tR.ReadLine());
    textCommon.unknownCondition = uint.Parse(tR.ReadLine());
    switch (textCommon.unknownCondition)
    {
      case 2147483648 /*0x80000000*/:
        byte[] numArray1 = new byte[432];
        for (int index = 0; index < numArray1.Length; ++index)
          numArray1[index] = (byte) 0;
        textCommon.unknownByte = numArray1;
        break;
      case 2415919104 /*0x90000000*/:
        byte[] numArray2 = new byte[88];
        for (int index = 0; index < numArray2.Length; ++index)
          numArray2[index] = (byte) 0;
        textCommon.unknownByte = numArray2;
        byte[] numArray3 = new byte[280];
        for (int index = 0; index < numArray3.Length; ++index)
          numArray3[index] = (byte) 0;
        textCommon.unknownByte2 = numArray3;
        break;
      default:
        byte[] numArray4 = new byte[392];
        for (int index = 0; index < numArray4.Length; ++index)
          numArray4[index] = (byte) 0;
        textCommon.unknownByte = numArray4;
        break;
    }
    return textCommon;
  }

  private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
  {
    int num = (int) MessageBox.Show("This application was created by SpikensbroR!\nCredits goes to Xadet for reversion!");
  }

  private enum ObjectType
  {
    End = -1, // 0xFFFFFFFF
    Object = 0,
    CommonControl = 2,
    Item = 4,
    Mover = 5,
    Ship = 6,
  }

  private enum AIType
  {
    Monster = 2,
    ClockWorks = 4,
    Pet = 5,
    BigMuscle = 6,
    Krrr = 7,
    Bear = 8,
    Meteonyker = 10, // 0x0000000A
    Monster2 = 100, // 0x00000064
  }

  public struct Vector3
  {
    public float X;
    public float Y;
    public float Z;
  }

  public class gObject
  {
    public int objectType;
    public float Angle;
    public frmDyoManager.Vector3 AxisRotation;
    public frmDyoManager.Vector3 Position;
    public frmDyoManager.Vector3 Scale;
    public int SetAI;
    public int ObjectID;
    public int Unknown1;
    public int AI;
    public int Unknown2;
  }

  public class gCommon
  {
    public int objectType;
    public float Angle;
    public frmDyoManager.Vector3 AxisRotation;
    public frmDyoManager.Vector3 Position;
    public frmDyoManager.Vector3 Scale;
    public int SetAI;
    public int ObjectID;
    public int Unknown1;
    public int AI;
    public int Unknown2;
    public uint unknownCondition;
    public byte[] unknownByte;
    public byte[] unknownByte2;
  }

  public class gMover
  {
    public int objectType;
    public float Angle;
    public frmDyoManager.Vector3 AxisRotation;
    public frmDyoManager.Vector3 Position;
    public frmDyoManager.Vector3 Scale;
    public int SetAI;
    public int ObjectID;
    public int Unknown1;
    public int AI;
    public int Unknown2;
    public byte Unknown3;
    public byte Unknown4;
    public string Name;
    public int Unknown5;
    public int Unknown6;
  }

  public class rMover
  {
    public int objectType;
    public float Angle;
    public frmDyoManager.Vector3 AxisRotation;
    public frmDyoManager.Vector3 Position;
    public frmDyoManager.Vector3 Scale;
    public int SetAI;
    public int ObjectID;
    public int Unknown1;
    public int AI;
    public int Unknown2;
    public byte[] Unknown3;
    public byte[] Unknown4;
    public byte[] Name;
    public int Unknown5;
    public int Unknown6;
  }
}
