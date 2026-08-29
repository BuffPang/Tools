using Microsoft.VisualBasic.CompilerServices;
using System.Collections;

namespace Ruby___Item_List_Creator
{
  [StandardModule]
  internal sealed class ResData
  {
    public static ResData.sItem[] xItem = new ResData.sItem[10001];
    public static ResData.sLabel xLabel;

    public struct sLabel
    {
      public ArrayList Header;
      public ArrayList Text;
      public ArrayList Job;
    }

    public struct sItem
    {
      public object Define;
      public object szText;
      public object szComment;
      public object Job;
      public object dwCost;
      public object szIcon;
      public object Level;
    }
  }
}
