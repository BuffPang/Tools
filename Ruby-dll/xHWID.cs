using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ruby.My;
using System;
using System.IO;
using System.Management;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

#nullable disable
namespace Ruby;

[StandardModule]
public sealed class xHWID
{
  public static string[] UserInfo = new string[6];

  public static bool IsEpvpUser() => Operators.CompareString(xHWID.UserInfo[1], "-", false) != 0;

  public static string[] GetUserInfo()
  {
    string hwid = xHWID.GetHWID();
    string end = new StreamReader(WebRequest.Create("http://elitepvpers.com/api/hwid.php?hash=" + hwid).GetResponse().GetResponseStream()).ReadToEnd();
    xHWID.UserInfo[0] = xHttp.StringBetween(ref end, "<userid>", "</userid>");
    xHWID.UserInfo[1] = xHttp.StringBetween(ref end, "<username>", "</username>");
    xHWID.UserInfo[2] = xHttp.StringBetween(ref end, "<joindate>", "</joindate>");
    xHWID.UserInfo[3] = xHttp.StringBetween(ref end, "<posts>", "</posts>");
    xHWID.UserInfo[4] = xHttp.StringBetween(ref end, "<thanks>", "</thanks>");
    xHWID.UserInfo[5] = xHttp.StringBetween(ref end, "<usergroup>", "</usergroup>");
    int num1 = checked (xHWID.UserInfo.Length - 1);
    int index = 0;
    while (index <= num1)
    {
      if (Operators.CompareString(xHWID.UserInfo[index], "", false) == 0)
        xHWID.UserInfo[index] = "-";
      checked { ++index; }
    }
    if (Operators.CompareString(xHWID.UserInfo[5], "-", false) == 0)
    {
      MyProject.Computer.Clipboard.SetText(xHWID.GetHWID());
      int num2 = (int) MessageBox.Show("Your hardware ID could not be found at elitepvpers.\r\nYour hardware ID has now been copied to the clipboard.\r\nPlease enter your hardware ID in at elitepvpers.", "Ruby - HWID", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }
    return new string[7]
    {
      xHWID.UserInfo[0],
      xHWID.UserInfo[1],
      xHWID.UserInfo[2],
      xHWID.UserInfo[3],
      xHWID.UserInfo[4],
      xHWID.UserInfo[5],
      hwid
    };
  }

  public static bool IsBanned()
  {
    return Operators.CompareString(xHWID.UserInfo[5], "Banned Users", false) == 0;
  }

  public static string GetHWID()
  {
    return xHWID.MD5StringHash(xHWID.ProfileInfo().szHwProfileGuid.ToString() + xHWID.GetDriveSerialNumber("C:\\"));
  }

  private static string MD5StringHash(string strString)
  {
    MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider();
    string str = "";
    byte[] bytes = Encoding.ASCII.GetBytes(strString);
    byte[] hash = cryptoServiceProvider.ComputeHash(bytes);
    int num = checked (hash.Length - 1);
    int index = 0;
    while (index <= num)
    {
      string Expression = Conversion.Hex(hash[index]);
      if (Strings.Len(Expression) == 1)
        Expression = "0" + Expression;
      str += Expression;
      checked { ++index; }
    }
    return str;
  }

  [DllImport("advapi32.dll", SetLastError = true)]
  private static extern bool GetCurrentHwProfile(IntPtr lpHwProfileInfo);

  [DllImport("kernel32.dll")]
  private static extern object GetVolumeInformation(
    string PathName,
    StringBuilder VolumeNameBuffer,
    uint VolumeNameSize,
    ref uint VolumeSerialNumber,
    ref uint MaximumComponentLength,
    ref uint FileSystemFlags,
    StringBuilder FileSystemNameBuffer,
    uint FileSystemNameSize);

  private static xHWID.HW_PROFILE_INFO ProfileInfo()
  {
    IntPtr num = IntPtr.Zero;
    try
    {
      xHWID.HW_PROFILE_INFO structure = new xHWID.HW_PROFILE_INFO();
      num = Marshal.AllocHGlobal(Marshal.SizeOf((object) structure));
      Marshal.StructureToPtr((object) structure, num, false);
      if (!xHWID.GetCurrentHwProfile(num))
        throw new Exception("Error can't get current hw profile!");
      Marshal.PtrToStructure(num, (object) structure);
      return structure;
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      throw new Exception(ex.ToString());
    }
    finally
    {
      if (!(num == IntPtr.Zero))
        Marshal.FreeHGlobal(num);
    }
  }

  private static string GetDriveSerialNumber(string drive)
  {
    string empty = string.Empty;
    ManagementObjectCollection.ManagementObjectEnumerator enumerator;
    using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher($"SELECT VolumeSerialNumber FROM Win32_LogicalDisk Where Name = '{Strings.Replace(Path.GetPathRoot(drive), "\\", string.Empty)}'"))
    {
      using (ManagementObjectCollection objectCollection = managementObjectSearcher.Get())
      {
        try
        {
          enumerator = objectCollection.GetEnumerator();
          if (enumerator.MoveNext())
            empty = Conversions.ToString(enumerator.Current["VolumeSerialNumber"]);
        }
        finally
        {
          enumerator?.Dispose();
        }
      }
    }
    return empty;
  }

  [StructLayout(LayoutKind.Sequential)]
  private class HW_PROFILE_INFO
  {
    [MarshalAs(UnmanagedType.U4)]
    public int dwDockInfo;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 39)]
    public string szHwProfileGuid;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80 /*0x50*/)]
    public string szHwProfileName;
  }

  private enum DockInfo
  {
    DOCKINFO_UNDOCKED = 1,
    DOCKINFO_DOCKED = 2,
    DOCKINFO_USER_SUPPLIED = 4,
    DOCKINFO_USER_DOCKED = 5,
    DOCKINFO_USER_UNDOCKED = 6,
  }
}
