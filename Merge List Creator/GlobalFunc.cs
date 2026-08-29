using Merge_List_Creator.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Merge_List_Creator
{
  [StandardModule]
  internal sealed class GlobalFunc
  {
    private const string AES_PASSWORD = "ai/HJ0AU?)%U!NAh047AW";

    public static void CreateDirectory(string Path)
    {
      if (Directory.Exists(Path))
        return;
      Directory.CreateDirectory(Path);
    }

    public static StreamReader CMDResponse(string cmd)
    {
      Process process = new Process();
      process.StartInfo.UseShellExecute = false;
      process.StartInfo.RedirectStandardOutput = true;
      process.StartInfo.FileName = "cmd.exe";
      process.StartInfo.Arguments = cmd;
      process.Start();
      return process.StandardOutput;
    }

    public static void DeleteUpdate(string[] Param)
    {
      if (Param.Length != 2 || Operators.CompareString(Param[1], "-Delete_Update", false) != 0)
        return;
      GlobalFunc.delay(1000);
      GlobalFunc.DeleteFile("Updater.exe");
    }

    public static void Message(string msg, ConsoleColor clr)
    {
      Console.ForegroundColor = clr;
      Console.WriteLine(msg);
    }

    public static object StringBetween(ref string total, string first, string last)
    {
      long num = (long) checked (total.IndexOf(first) + first.Length + 1);
      return (object) Strings.Trim(Strings.Mid(total, checked ((int) num), checked (total.Substring((int) num).IndexOf(last) + 1)));
    }

    public static string CallWebPage(string url)
    {
      string end;
      try
      {
        end = new StreamReader(((HttpWebResponse) ((HttpWebRequest) WebRequest.Create(url)).GetResponse()).GetResponseStream()).ReadToEnd();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        end = Conversions.ToString(0);
        ProjectData.ClearProjectError();
      }
      return end;
    }

    public static StreamReader CallWebStream(string url)
    {
      StreamReader streamReader;
      try
      {
        streamReader = new StreamReader(((HttpWebResponse) ((HttpWebRequest) WebRequest.Create(url)).GetResponse()).GetResponseStream());
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        streamReader = new StreamReader(GlobalFunc.CallWebPage(url));
        ProjectData.ClearProjectError();
      }
      return streamReader;
    }

    public static string StringToHex(string StrToHex)
    {
      string str = (string) null;
      long num1 = 1;
      long num2 = (long) Strings.Len(StrToHex);
      long num3 = num1;
      while (num3 <= num2)
      {
        string Expression = Conversion.Hex(Strings.Asc(Strings.Mid(StrToHex, checked ((int) num3), 1)));
        if (Strings.Len(Expression) == 1)
          Expression = "0" + Expression;
        str = str + "%" + Expression;
        checked { ++num3; }
      }
      return str;
    }

    public static string HexToString(string hex)
    {
      StringBuilder stringBuilder = new StringBuilder(hex.Length / 2);
      int num1 = 0;
      int num2 = checked (hex.Length - 2);
      int startIndex = num1;
      while (startIndex <= num2)
      {
        stringBuilder.Append(Strings.Chr((int) Convert.ToByte(hex.Substring(startIndex, 2), 16)));
        checked { startIndex += 2; }
      }
      return stringBuilder.ToString();
    }

    public static bool NetworkAviable()
    {
      return MyProject.Computer.Network.IsAvailable;
    }

    public static bool NetworkFileCheck(string FileName)
    {
      bool flag;
      try
      {
        ((HttpWebRequest) WebRequest.Create(FileName)).GetResponse();
        flag = true;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        flag = false;
        ProjectData.ClearProjectError();
      }
      return flag;
    }

    public static void SaveFile(string FileName, string Content, bool Delete = true)
    {
      try
      {
        if (Delete)
          System.IO.File.Delete(FileName);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        ProjectData.ClearProjectError();
      }
      System.IO.File.AppendAllText(FileName, Content);
    }

    public static void DeleteFile(string FileName)
    {
      if (!System.IO.File.Exists(FileName))
        return;
      System.IO.File.Delete(FileName);
    }

    public static string MD5StringHash(string strString)
    {
      MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
      string str = "";
      byte[] bytes = Encoding.ASCII.GetBytes(strString);
      byte[] hash = cryptoServiceProvider.ComputeHash(bytes);
      int num1 = 0;
      int num2 = checked (hash.Length - 1);
      int index = num1;
      while (index <= num2)
      {
        string Expression = Conversion.Hex(hash[index]);
        if (Strings.Len(Expression) == 1)
          Expression = "0" + Expression;
        str += Expression;
        checked { ++index; }
      }
      return str;
    }

    public static string MD5FileHash(string sFile)
    {
      if (Information.IsNothing((object) sFile))
        return (string) null;
      MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
      string str = "";
      FileStream fileStream = new FileStream(sFile, FileMode.Open, FileAccess.Read, FileShare.Read, 8192);
      cryptoServiceProvider.ComputeHash((Stream) fileStream);
      fileStream.Close();
      byte[] hash = cryptoServiceProvider.Hash;
      int num1 = 0;
      int num2 = checked (hash.Length - 1);
      int index = num1;
      while (index <= num2)
      {
        string Expression = Conversion.Hex(hash[index]);
        if (Strings.Len(Expression) == 1)
          Expression = "0" + Expression;
        str += Expression;
        checked { ++index; }
      }
      return str;
    }
        /*
    public static void CheckUserAuth()
    {
      if (GlobalHWID.IsUser(GlobalHWID.GetUserInfo(false)[5], GlobalHWID.UserGroup.Premium))
        return;
      GlobalFunc.Message("Du bist kein Premium User oder darüber!", ConsoleColor.Yellow);
      Process.GetCurrentProcess().Kill();
    }
        */
    public static void Terminate()
    {
      Process.GetCurrentProcess().Kill();
    }

    public static long StrCount(string sText, string sFind)
    {
      if (Strings.Len(sFind) == 0)
        return -1;
        long num1 = 0L;
        long num2 = 0L;
            do
      {
        num1 = (long) Strings.InStr(checked ((int) (num1 + 1L)), sText, sFind, CompareMethod.Text);
        if (num1 > 0L)
          checked { ++num2; }
      }
      while (num1 != 0L);
      return num2;
    }

    public static void delay(int zeit)
    {
      Thread.Sleep(zeit);
    }

    public static string[] AddLineToStringArray(string[] Array, string Line)
    {
      string[] strArray = new string[checked (Array.Length + 1)];
      int num1 = 0;
      int num2 = checked (Array.Length - 1);
      int index = num1;
      while (index <= num2)
      {
        strArray[index] = Array[index];
        checked { ++index; }
      }
      strArray[Array.Length] = Line;
      return strArray;
    }

    public static object Encrypt(string StrToCrypt)
    {
      RijndaelManaged rijndaelManaged = new RijndaelManaged();
      MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
      byte[] hash = cryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("ai/HJ0AU?)%U!NAh047AW"));
      cryptoServiceProvider.Clear();
      rijndaelManaged.Key = hash;
      rijndaelManaged.GenerateIV();
      byte[] iv = rijndaelManaged.IV;
      MemoryStream memoryStream = new MemoryStream();
      memoryStream.Write(iv, 0, iv.Length);
      CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, rijndaelManaged.CreateEncryptor(), CryptoStreamMode.Write);
      byte[] bytes = Encoding.UTF8.GetBytes(StrToCrypt);
      cryptoStream.Write(bytes, 0, bytes.Length);
      cryptoStream.FlushFinalBlock();
      return (object) Convert.ToBase64String(memoryStream.ToArray());
    }

    public static string Decrypt(string StrToDecrypt)
    {
      string str;
      try
      {
        RijndaelManaged rijndaelManaged = new RijndaelManaged();
        int count1 = 16;
        MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
        byte[] hash = cryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("ai/HJ0AU?)%U!NAh047AW"));
        cryptoServiceProvider.Clear();
        MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(StrToDecrypt));
        byte[] buffer = new byte[16];
        memoryStream.Read(buffer, 0, count1);
        rijndaelManaged.IV = buffer;
        rijndaelManaged.Key = hash;
        CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, rijndaelManaged.CreateDecryptor(), CryptoStreamMode.Read);
        byte[] numArray = new byte[checked ((int) (memoryStream.Length - (long) count1) + 1)];
        int count2 = cryptoStream.Read(numArray, 0, numArray.Length);
        str = Encoding.UTF8.GetString(numArray, 0, count2);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        str = StrToDecrypt;
        ProjectData.ClearProjectError();
      }
      return str;
    }

    public static bool Registry_Write(string Folder, string Name, string Value)
    {
      bool flag;
      try
      {
        Registry.CurrentUser.OpenSubKey("Software", true).CreateSubKey("xSedrika\\" + Folder).SetValue(Name, (object) Value);
        flag = true;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        flag = false;
        ProjectData.ClearProjectError();
      }
      return flag;
    }

    public static object Registry_Read(string Folder, string Name, string Default_Value)
    {
      object obj;
      try
      {
        RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\xSedrika\\" + Folder, false);
        object objectValue;
        try
        {
          objectValue = RuntimeHelpers.GetObjectValue(registryKey.GetValue(Name));
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          obj = (object) Default_Value;
          ProjectData.ClearProjectError();
          goto label_5;
        }
        obj = objectValue;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        obj = (object) false;
        ProjectData.ClearProjectError();
      }
label_5:
      return obj;
    }

    public static object RegistryDeleteTree(string Folder)
    {
      object obj;
      try
      {
        Registry.CurrentUser.OpenSubKey("Software\\xSedrika\\", true).DeleteSubKeyTree(Folder);
        obj = (object) true;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        obj = (object) false;
        ProjectData.ClearProjectError();
      }
      return obj;
    }

    public static string RegistryGetVersion(string Folder, string Default_Value)
    {
      string str;
      try
      {
        RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\xSedrika\\" + Folder, false);
        object objectValue;
        try
        {
          objectValue = RuntimeHelpers.GetObjectValue(registryKey.GetValue("Version"));
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          str = Default_Value;
          ProjectData.ClearProjectError();
          goto label_5;
        }
        str = Conversions.ToString(objectValue);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        str = Conversions.ToString(false);
        ProjectData.ClearProjectError();
      }
label_5:
      return str;
    }
        /*
    public static bool CheckUpdate(string __VER, string CheckLink, string Param)
    {
      string Right = GlobalFunc.CallWebPage(CheckLink);
      if (Operators.CompareString(__VER, Right, false) == 0)
        return false;
      GlobalFunc.Message("Es ist ein Update auf Version " + Right + " verfügbar.", ConsoleColor.Yellow);
      GlobalFunc.Message("Möchtest du das Update herunterladen ? (J/N)", ConsoleColor.Yellow);
      string Left = Console.ReadLine();
      if (Operators.CompareString(Left, "J", false) == 0 || Operators.CompareString(Left, "j", false) == 0)
      {
        GlobalFunc.Message("Downloading Updater", ConsoleColor.Yellow);
        WebClient webClient = new WebClient();
        Uri address = new Uri("http://xSedrika.co.de/xSedrika_Manager/Updater.exe");
        webClient.DownloadFileAsync(address, MyProject.Computer.FileSystem.CurrentDirectory + "/Updater.exe");
        do
          ;
        while (webClient.IsBusy);
        GlobalFunc.Message("Download abgeschlossen", ConsoleColor.Green);
        Thread.Sleep(1000);
        Process.Start("Updater.exe", "\"" + Process.GetCurrentProcess().ProcessName + ".exe\" " + Param);
        Process.GetCurrentProcess().Kill();
      }
      else if (Operators.CompareString(Left, "N", false) == 0 || Operators.CompareString(Left, "n", false) == 0)
      {
        GlobalFunc.Message("Das Programm wird in 3 Sekunden beendet.", ConsoleColor.Yellow);
        Thread.Sleep(3000);
        Process.GetCurrentProcess().Kill();
      }
      return true;
    }
        */
  }
}
