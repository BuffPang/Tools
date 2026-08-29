using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

#nullable disable
namespace Ruby___Item_Editor;

public class Resource
{
  [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  private static extern int SetProcessWorkingSetSize(
    IntPtr hProcess,
    int dwMinimumWorkingSetSize,
    int dwMaximumWorkingSetSize);

  public static int Clear()
  {
    Resource.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
    return 0;
  }
}
