using Microsoft.VisualBasic.CompilerServices;
using Ruby;
using System.IO;

#nullable disable
namespace Ruby___Item_Editor;

[StandardModule]
internal sealed class INI
{
  private const string lpszFileName = "Ruby.ini";
  public static int __Version = 15;
  public static string __FileName = "propItem.txt";
  public static bool __NeedStringList = true;
  public static bool[] __Clr = new bool[4]
  {
    false,
    false,
    false,
    false
  };
  public static bool __ClearResources = false;

  public static bool InitSettings()
  {
    if (!File.Exists("Ruby.ini"))
      return false;
    Scanner.Load("Ruby.ini");
    while (!Scanner.Finished)
    {
      Scanner.GetToken();
      string token = Scanner.Token;
      if (Operators.CompareString(token, "Version", false) == 0)
      {
        INI.__Version = Conversions.ToInteger(Scanner.GetToken());
        if (INI.__Version < 15 | INI.__Version > 19)
          INI.__Version = 15;
      }
      else if (Operators.CompareString(token, "FileName", false) == 0)
        INI.__FileName = Scanner.GetToken();
      else if (Operators.CompareString(token, "UseStringList", false) == 0)
        INI.__NeedStringList = Conversions.ToBoolean(Scanner.GetToken());
      else if (Operators.CompareString(token, "ClearResources", false) == 0)
        INI.__ClearResources = Conversions.ToBoolean(Scanner.GetToken());
      else if (Operators.CompareString(token, "ClrItemSet", false) == 0)
        INI.__Clr[0] = Conversions.ToBoolean(Scanner.GetToken());
      else if (Operators.CompareString(token, "ClrItemUlti", false) == 0)
        INI.__Clr[1] = Conversions.ToBoolean(Scanner.GetToken());
      else if (Operators.CompareString(token, "ClrItemMale", false) == 0)
        INI.__Clr[2] = Conversions.ToBoolean(Scanner.GetToken());
      else if (Operators.CompareString(token, "ClrItemFemale", false) == 0)
        INI.__Clr[3] = Conversions.ToBoolean(Scanner.GetToken());
    }
    return true;
  }
}
