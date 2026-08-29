using Microsoft.VisualBasic.CompilerServices;
using System;
using System.IO;

namespace Ruby___Item_List_Creator
{
  [StandardModule]
  internal sealed class Ruby
  {
    [STAThread]
    public static void Main()
    {
      Console.Title = "Ruby - ACP Item List Creator";
      Ruby.Notice("Loading Items", ConsoleColor.Green);
      Console.WriteLine("--------------------------------------------------------------------------");
      Scanner.LoadHeader("defineJob.h", ref ResData.xLabel.Job, "JOB_");
      Scanner.LoadHeader("defineItem.h", ref ResData.xLabel.Header, "II_");
      Scanner.LoadString("propItem.txt.txt");
      Scanner.Load("propItem.txt");
      string contents = (string) null + "-- Ruby - Item List Creator\r\n" + "-- Copyright ©2013, Sedrika\r\n" + "\r\n";
      if (File.Exists("ITEM_TBL.sql"))
        File.Delete("ITEM_TBL.sql");
      File.AppendAllText("ITEM_TBL.sql", contents);
      int num1 = 0;
      int num2 = checked (Scanner.ItemCount - 1);
      int index = num1;
      while (index <= num2)
      {
        string str = "[" + Conversions.ToString(checked (index + 1)) + "/" + Conversions.ToString(Scanner.ItemCount) + "] ";
        string[] itemInfo = CFunction.GetItemInfo(Conversions.ToString(ResData.xItem[index].Define));
        Ruby.Notice(str + itemInfo[8], ConsoleColor.Yellow);
        File.AppendAllText("ITEM_TBL.sql", "INSERT INTO [ADMINPANEL_DBF].[dbo].[ITEM_TBL] ( [ID], [Name], [Command], [Image], [Level], [Cost], [Job] ) VALUES( N'" + itemInfo[1] + "', N'" + itemInfo[8] + "', N'" + itemInfo[9] + "', N'" + itemInfo[6] + "', N'" + itemInfo[5] + "', N'" + itemInfo[7] + "', N'" + itemInfo[4] + "' )\r\n");
        checked { ++index; }
      }
    }

    private static void Notice(string Message, ConsoleColor clr)
    {
      Console.ForegroundColor = clr;
      Console.Write("[INFO] ");
      Console.ForegroundColor = ConsoleColor.White;
      Console.WriteLine(Message);
    }
  }
}
