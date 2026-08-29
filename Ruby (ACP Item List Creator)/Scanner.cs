using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections;
using System.IO;

namespace Ruby___Item_List_Creator
{
  [StandardModule]
  internal sealed class Scanner
  {
    private static ulong xPos = 0;
    private static string Token = (string) null;
    private static string Content = (string) null;
    public static bool Finished = false;
    public static int ItemCount = 0;
    private static Scanner.TokenType eTokenType;

    public static void LoadHeader(string lpszFile, ref ArrayList Header, string ntk)
    {
      Scanner.Finished = false;
      Scanner.xPos = 0UL;
      Scanner.Content = File.ReadAllText(lpszFile);
      Header = new ArrayList();
      do
      {
        Scanner.GetToken();
      }
      while (!Scanner.Token.StartsWith(ntk));
      while (!Scanner.Finished)
      {
        if (Operators.CompareString(Scanner.Token, "#define", false) == 0)
          Scanner.GetToken();
        Header.Add((object) Scanner.Token);
        Scanner.GetToken();
        if (Operators.CompareString(Scanner.Token, "#endif", false) == 0)
        {
          Scanner.Finished = true;
          break;
        }
      }
    }

    public static void LoadString(string lpszFile)
    {
      Scanner.Finished = false;
      Scanner.xPos = 0UL;
      Scanner.Content = File.ReadAllText(lpszFile);
      ResData.xLabel.Text = new ArrayList();
      Scanner.GetToken();
      while (!Scanner.Finished)
      {
        if (Scanner.Token.IndexOf("IDS", 0) != 0)
          Scanner.GetToken();
        ResData.xLabel.Text.Add((object) Scanner.Token);
        Scanner.GetLastFull();
        ResData.xLabel.Text.Add((object) Scanner.Token);
        Scanner.GetToken();
      }
    }

    public static void Load(string lpszFile)
    {
      Scanner.Finished = false;
      Scanner.xPos = 0UL;
      Scanner.Content = File.ReadAllText(lpszFile);
      while (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0)
      {
        Scanner.GetToken();
        if (Operators.CompareString(Scanner.Token, (string) null, false) == 0)
          break;
        ResData.xItem[Scanner.ItemCount].Define = (object) Scanner.GetToken();
        ResData.xItem[Scanner.ItemCount].szText = (object) Scanner.GetToken();
        int num1 = 0;
        do
        {
          Scanner.GetToken();
          checked { ++num1; }
        }
        while (num1 <= 4);
        ResData.xItem[Scanner.ItemCount].Job = (object) Scanner.GetToken();
        int num2 = 0;
        do
        {
          Scanner.GetToken();
          checked { ++num2; }
        }
        while (num2 <= 2);
        ResData.xItem[Scanner.ItemCount].dwCost = (object) Scanner.GetToken();
        int num3 = 0;
        do
        {
          Scanner.GetToken();
          checked { ++num3; }
        }
        while (num3 <= 102);
        ResData.xItem[Scanner.ItemCount].Level = (object) Scanner.GetToken();
        int num4 = 0;
        do
        {
          Scanner.GetToken();
          checked { ++num4; }
        }
        while (num4 <= 2);
        ResData.xItem[Scanner.ItemCount].szIcon = (object) Scanner.GetToken().Replace("\"", "");
        int num5 = 0;
        do
        {
          Scanner.GetToken();
          checked { ++num5; }
        }
        while (num5 <= 1);
        ResData.xItem[Scanner.ItemCount].szComment = (object) Scanner.GetToken();
        Scanner.GetLastFull();
        checked { ++Scanner.ItemCount; }
      }
    }

    private static bool IsWhite(ref char c)
    {
      return c > char.MinValue && c <= ' ';
    }

    public static void GetLastFull()
    {
      string str = (string) null;
      for (; Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0; Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One)))
      {
        char c = Conversions.ToChar(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1));
        if (!Scanner.IsWhite(ref c) || Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\r", false) == 0)
          break;
      }
      for (; Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0 && Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\r", false) != 0; Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One)))
        str += Scanner.Content.Substring(checked ((int) Scanner.xPos), 1);
      if (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0 && Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\r", false) == 0)
        Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), new Decimal(2L)));
      if (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) >= 0)
        Scanner.Finished = true;
      Scanner.Token = str;
    }

    public static string GetToken()
    {
      string str = (string) null;
      for (; Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0; Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One)))
      {
        char c = Conversions.ToChar(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1));
        if (!Scanner.IsWhite(ref c))
          break;
      }
      bool flag;
      do
      {
        flag = false;
        for (; Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0; Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One)))
        {
          char c = Conversions.ToChar(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1));
          if (!Scanner.IsWhite(ref c))
            break;
        }
        while (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0 && Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "/", false) == 0)
        {
          Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
          if (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "/", false) == 0)
          {
            Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
            while (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0 && Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\r", false) != 0)
              Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
            if (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0 && Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\r", false) == 0)
              Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), new Decimal(2L)));
          }
          else if (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "*", false) == 0)
          {
            do
            {
              Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
            }
            while (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 2), "*/", false) != 0);
            Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), new Decimal(2L)));
          }
          else
          {
            Scanner.xPos = Convert.ToUInt64(Decimal.Subtract(new Decimal(Scanner.xPos), Decimal.One));
            goto label_24;
          }
          flag = true;
        }
      }
      while (flag);
label_24:
      while (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) < 0)
      {
        char c = Conversions.ToChar(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1));
        if (!Scanner.IsWhite(ref c))
        {
          if (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\"", false) == 0)
          {
            do
            {
              str += Scanner.Content.Substring(checked ((int) Scanner.xPos), 1);
              Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
            }
            while (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 1), "\"", false) != 0);
          }
          str += Scanner.Content.Substring(checked ((int) Scanner.xPos), 1);
          Scanner.xPos = Convert.ToUInt64(Decimal.Add(new Decimal(Scanner.xPos), Decimal.One));
          if (Operators.CompareString(Scanner.Content.Substring(checked ((int) Scanner.xPos), 2), "//", false) == 0)
            break;
        }
        else
          break;
      }
      if (Decimal.Compare(new Decimal(Scanner.xPos), new Decimal(Scanner.Content.Length)) >= 0)
      {
        Scanner.Finished = true;
        Scanner.eTokenType = Scanner.TokenType.DELIMITER;
      }
      Scanner.Token = str;
      return str;
    }

    public static string GetLangApplet()
    {
      Scanner.GetToken();
      Scanner.GetToken();
      string token = Scanner.Token;
      Scanner.GetToken();
      Scanner.Token = token;
      return token;
    }

    private enum TokenType
    {
      TEMP,
      DELIMITER,
      IDENTIFIER,
      NUMBER,
      HEX,
      KEYWORD,
      xSTRING,
      BLOCK,
    }
  }
}
