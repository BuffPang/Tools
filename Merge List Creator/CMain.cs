using Merge_List_Creator.My;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Diagnostics;
using System.IO;

namespace Merge_List_Creator
{
  [StandardModule]
  internal sealed class CMain
  {
    private static object FileName = (object) "Sensation_";
    private static object FileEnding = (object) ".res";
    private static object Version = (object) "V0.01";
    private static object Encryption = (object) "0x57";
    private static object MaxFileSize = (object) 25165824;
    private static object Path = (object) (MyProject.Computer.FileSystem.CurrentDirectory + "\\");
    private static string[] Black_Folder = new string[1];
    private static string[] Black_File = new string[1];
    private static string[] Black_Wild = new string[1];

    [STAThread]
    public static void Main()
    {
      Console.Title = "Merge List Creator v2";
      GlobalFunc.Message(">> Merge List Creator v2", ConsoleColor.Green);
      GlobalFunc.Message((string) null, ConsoleColor.White);
      CMain.InitSettings();
      CMain.InitBlackList();
      string str1 = (string) null;
      StreamReader streamReader = GlobalFunc.CMDResponse(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object) "/c dir \"", CMain.Path), (object) "\" /S /B /A:D")));
      string[] Array = new string[1];
      GlobalFunc.CreateDirectory("..\\ResClient");
      while (!streamReader.EndOfStream)
      {
        string str2 = streamReader.ReadLine();
        if (!CMain.CheckBlackList(str2))
        {
          string Line = str2.Replace(Conversions.ToString(CMain.Path), "");
          Array = GlobalFunc.AddLineToStringArray(Array, Line);
          GlobalFunc.CreateDirectory("..\\ResClient\\" + Line);
        }
      }
      streamReader.Close();
      string str3 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) str1, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object) "version \"", CMain.Version), (object) '"'), (object) "\r\n"))), Operators.ConcatenateObject(Operators.ConcatenateObject((object) "encryptionKey ", CMain.Encryption), (object) "\r\n")));
      GlobalFunc.Message("CreateList: Resource", ConsoleColor.Yellow);
      string str4 = Conversions.ToString(Operators.ConcatenateObject((object) str3, CMain.CreateList("")));
      int num1 = 1;
      int num2 = checked (Array.Length - 1);
      int index = num1;
      while (index <= num2)
      {
        if (Directory.GetFiles(Array[index]).Length > 0)
        {
          GlobalFunc.Message("CreateList: " + Array[index], ConsoleColor.Yellow);
          str4 = Conversions.ToString(Operators.ConcatenateObject((object) str4, CMain.CreateList(Array[index])));
        }
        checked { ++index; }
      }
      GlobalFunc.DeleteFile(MyProject.Computer.FileSystem.SpecialDirectories.Temp + "\\merge2.exe");
    }

    public static void InitSettings()
    {
      if (!File.Exists("Merge List Creator.txt"))
        GlobalFunc.Terminate();
      StreamReader streamReader = new StreamReader("Merge List Creator.txt");
      if (streamReader.EndOfStream)
        return;
      string Left1 = streamReader.ReadLine();
      while (Operators.CompareString(Left1, "Settings", false) != 0)
        Left1 = streamReader.ReadLine();
      string Left2 = streamReader.ReadLine();
      while (Operators.CompareString(Left2, "{", false) != 0)
        Left2 = streamReader.ReadLine();
      while (Operators.CompareString(Left2, "}", false) != 0)
      {
        Left2 = streamReader.ReadLine();
        if (Left2.Contains("\t"))
        {
          string[] strArray = Left2.Split('\t');
          string Left3 = strArray[0];
          if (Operators.CompareString(Left3, "FileSize", false) == 0)
            CMain.MaxFileSize = (object) strArray[1];
          else if (Operators.CompareString(Left3, "FileEnding", false) == 0)
            CMain.FileEnding = (object) strArray[1];
          else if (Operators.CompareString(Left3, "FilePrefix", false) == 0)
            CMain.FileName = (object) strArray[1];
        }
      }
    }

    public static void InitBlackList()
    {
      if (!File.Exists("Merge List Creator.txt"))
        GlobalFunc.Terminate();
      StreamReader streamReader = new StreamReader("Merge List Creator.txt");
      if (streamReader.EndOfStream)
        return;
      string Left1 = streamReader.ReadLine();
      while (Operators.CompareString(Left1, "IgnoreResource", false) != 0)
        Left1 = streamReader.ReadLine();
      string Left2 = streamReader.ReadLine();
      while (Operators.CompareString(Left2, "{", false) != 0)
        Left2 = streamReader.ReadLine();
      while (Operators.CompareString(Left2, "}", false) != 0)
      {
        Left2 = streamReader.ReadLine();
        if (Left2.Contains("\t"))
        {
          string[] strArray = Left2.Split('\t');
          string Left3 = strArray[0];
          if (Operators.CompareString(Left3, "Wild", false) == 0)
            CMain.Black_Wild = GlobalFunc.AddLineToStringArray(CMain.Black_Wild, strArray[1]);
          else if (Operators.CompareString(Left3, "File", false) == 0)
            CMain.Black_File = GlobalFunc.AddLineToStringArray(CMain.Black_File, strArray[1]);
          else if (Operators.CompareString(Left3, "Folder", false) == 0)
            CMain.Black_Folder = GlobalFunc.AddLineToStringArray(CMain.Black_Folder, strArray[1]);
        }
      }
    }

    public static bool CheckBlackList(string str)
    {
      if (Operators.CompareString(str, "", false) != 0)
      {
        int num1 = 1;
        int num2 = checked (CMain.Black_Wild.Length - 1);
        int index1 = num1;
        while (index1 <= num2)
        {
          if (str.EndsWith(CMain.Black_Wild[index1]))
            return true;
          checked { ++index1; }
        }
        int num3 = 1;
        int num4 = checked (CMain.Black_Folder.Length - 1);
        int index2 = num3;
        while (index2 <= num4)
        {
          if (str.EndsWith(CMain.Black_Folder[index2]))
            return true;
          checked { ++index2; }
        }
        int num5 = 1;
        int num6 = checked (CMain.Black_File.Length - 1);
        int index3 = num5;
        while (index3 <= num6)
        {
          if (str.EndsWith(CMain.Black_File[index3]))
            return true;
          checked { ++index3; }
        }
      }
      return false;
    }

    public static object CreateList(string Folder)
    {
      int num1 = 0;
      int num2 = 0;
      int num3 = 0;
      string str1 = (string) null;
      string[] files = Directory.GetFiles(Conversions.ToString(Operators.ConcatenateObject(CMain.Path, (object) Folder)));
      int num4 = 0;
      int num5 = checked (files.Length - 1);
      int num6;
      for (int index = num4; index <= num5; index = checked (num6 + 1))
      {
        if (Operators.CompareString(Folder, "", false) != 0 & !Folder.EndsWith("\\"))
          Folder += "\\";
        string str2 = (num1 >= 10 ? Conversions.ToString(Operators.ConcatenateObject((object) str1, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object) ("\r\nresource 1 \"..\\ResClient\\" + Folder), CMain.FileName), (object) num1), CMain.FileEnding), (object) '"'), (object) "\r\n"))) : Conversions.ToString(Operators.ConcatenateObject((object) str1, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object) ("\r\nresource 1 \"..\\ResClient\\" + Folder), CMain.FileName), (object) "0"), (object) num1), CMain.FileEnding), (object) '"'), (object) "\r\n")))) + "{";
        while (Operators.ConditionalCompareObjectLess((object) num3, CMain.MaxFileSize, false))
        {
          try
          {
            string str3 = files[index].Replace(Conversions.ToString(CMain.Path), "");
            if (!CMain.CheckBlackList(str3) & Operators.CompareString(str3, "", false) != 0 & new DirectoryInfo(str3).Attributes != FileAttributes.Directory)
            {
              str2 = str2 + "\r\n\tfile \"" + str3 + "\"";
              num3 = checked ((int) ((long) num3 + MyProject.Computer.FileSystem.GetFileInfo(str3).Length));
            }
          }
          catch (Exception ex)
          {
            ProjectData.SetProjectError(ex);
            Console.WriteLine("i: {0}, FileCount: {1}", (object) index, (object) num2);
            ProjectData.ClearProjectError();
          }
          checked { ++num2; }
          checked { ++index; }
          if (num2 >= checked (files.Length - 0))
            break;
        }
        num6 = checked (index - 1);
        num3 = 0;
        string Content = str2 + "\r\n" + "}";
        checked { ++num1; }
        GlobalFunc.SaveFile("Resource.txt", Content, true);
        CMain.RunMerge();
        str1 = (string) null;
        if (num2 >= checked (files.Length - 1) | num6 >= checked (files.Length - 1))
          break;
      }
      return (object) str1;
    }

    public static StreamReader MergeResponse()
    {
      if (!File.Exists(MyProject.Computer.FileSystem.SpecialDirectories.Temp + "\\merge2.exe"))
        File.WriteAllBytes(MyProject.Computer.FileSystem.SpecialDirectories.Temp + "\\merge2.exe", Merge_List_Creator.My.Resources.Resources.merge2);
      Process process = new Process();
      process.StartInfo.UseShellExecute = false;
      process.StartInfo.RedirectStandardOutput = true;
      process.StartInfo.FileName = MyProject.Computer.FileSystem.SpecialDirectories.Temp + "\\merge2.exe";
      process.StartInfo.WorkingDirectory = MyProject.Computer.FileSystem.CurrentDirectory;
      process.Start();
      return process.StandardOutput;
    }

    public static void RunMerge()
    {
      StreamReader streamReader = CMain.MergeResponse();
      while (!streamReader.EndOfStream)
      {
        string msg = streamReader.ReadLine();
        if (!msg.Contains(".\\resource.txt"))
          GlobalFunc.Message(msg, ConsoleColor.White);
      }
      streamReader.Close();
    }
  }
}
