using Microsoft.VisualBasic.CompilerServices;

namespace Ruby___Item_List_Creator
{
  [StandardModule]
  internal sealed class CFunction
  {
    public static string[] GetItemInfo(string dwID)
    {
      string[] strArray = new string[10];
      int num1 = 0;
      int num2 = checked (ResData.xLabel.Header.Count - 1);
      int index1 = num1;
      while (index1 <= num2)
      {
        if (Operators.ConditionalCompareObjectEqual(ResData.xLabel.Header[index1], (object) dwID, false))
        {
          strArray[0] = Conversions.ToString(ResData.xLabel.Header[index1]);
          strArray[1] = Conversions.ToString(ResData.xLabel.Header[checked (index1 + 1)]);
          break;
        }
        checked { ++index1; }
      }
      int num3 = 0;
      int num4 = checked (Scanner.ItemCount - 1);
      int index2 = num3;
      while (index2 <= num4)
      {
        if (Operators.ConditionalCompareObjectEqual(ResData.xItem[index2].Define, (object) strArray[0], false))
        {
          strArray[2] = Conversions.ToString(ResData.xItem[index2].szText);
          strArray[3] = Conversions.ToString(ResData.xItem[index2].szComment);
          int num5 = 0;
          int num6 = checked (ResData.xLabel.Job.Count - 1);
          int index3 = num5;
          while (index3 <= num6)
          {
            if (Operators.ConditionalCompareObjectEqual(ResData.xItem[index2].Job, (object) "=", false))
            {
              strArray[4] = "0";
              break;
            }
            if (Operators.ConditionalCompareObjectEqual(ResData.xItem[index2].Job, ResData.xLabel.Job[index3], false))
            {
              strArray[4] = Conversions.ToString(ResData.xLabel.Job[checked (index3 + 1)]);
              break;
            }
            checked { ++index3; }
          }
          strArray[5] = Conversions.ToString(ResData.xItem[index2].Level);
          strArray[6] = Conversions.ToString(ResData.xItem[index2].szIcon);
          strArray[7] = Conversions.ToString(ResData.xItem[index2].dwCost);
          if (Operators.CompareString(strArray[5], "=", false) == 0)
            strArray[5] = "0";
          if (Operators.CompareString(strArray[7], "=", false) == 0)
            strArray[7] = "0";
          strArray[7] = strArray[7].Replace(",", "").Replace("\"", "");
        }
        checked { ++index2; }
      }
      int num7 = 0;
      int num8 = checked (ResData.xLabel.Text.Count - 3);
      int index4 = num7;
      while (index4 <= num8)
      {
        if (Operators.ConditionalCompareObjectEqual(ResData.xLabel.Text[index4], (object) strArray[2], false))
        {
          strArray[8] = !Operators.ConditionalCompareObjectNotEqual(ResData.xLabel.Text[checked (index4 + 1)], (object) "", false) ? Conversions.ToString(ResData.xLabel.Text[checked (index4 + 1)]) : ResData.xLabel.Text[checked (index4 + 1)].ToString().Replace("'", "''");
          strArray[9] = !Operators.ConditionalCompareObjectNotEqual(ResData.xLabel.Text[checked (index4 + 3)], (object) "", false) ? Conversions.ToString(ResData.xLabel.Text[checked (index4 + 3)]) : ResData.xLabel.Text[checked (index4 + 3)].ToString().Replace("'", "''");
        }
        checked { ++index4; }
      }
      return strArray;
    }
  }
}
