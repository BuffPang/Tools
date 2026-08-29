using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

#nullable disable
namespace Ruby;

public class xHttp
{
  [AccessedThroughProperty("Client")]
  private static WebClient _Client;
  private static CookieContainer cookieCon;
  private static HttpWebRequest request;
  private static HttpWebResponse response;
  public static string ResponseValue;

  static xHttp()
  {
    xHttp.Client = new WebClient();
    xHttp.cookieCon = new CookieContainer();
  }

  private static WebClient Client
  {
    get => xHttp._Client;
    [MethodImpl(MethodImplOptions.Synchronized)] set => xHttp._Client = value;
  }

  public static string GetResponse(string url)
  {
    string response;
    try
    {
      xHttp.request = (HttpWebRequest) WebRequest.Create(url);
      xHttp.request.CookieContainer = xHttp.cookieCon;
      xHttp.response = (HttpWebResponse) xHttp.request.GetResponse();
      response = new StreamReader(xHttp.response.GetResponseStream(), Encoding.Default).ReadToEnd();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Console.WriteLine(ex.Message);
      response = (string) null;
      ProjectData.ClearProjectError();
    }
    return response;
  }

  public static string GetResponse(string url, string post)
  {
    string response;
    try
    {
      xHttp.request = (HttpWebRequest) WebRequest.Create(url);
      xHttp.request.Method = "POST";
      xHttp.request.CookieContainer = xHttp.cookieCon;
      xHttp.request.UserAgent = "xSedrika/Ruby 1.0";
      xHttp.request.ContentType = "application/x-www-form-urlencoded;charset=iso-8859-1";
      byte[] bytes = Encoding.Default.GetBytes(post);
      xHttp.request.ContentLength = (long) bytes.Length;
      xHttp.request.GetRequestStream().Write(bytes, 0, bytes.Length);
      xHttp.response = (HttpWebResponse) xHttp.request.GetResponse();
      response = new StreamReader(xHttp.response.GetResponseStream(), Encoding.Default).ReadToEnd();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Console.WriteLine(ex.Message);
      response = (string) null;
      ProjectData.ClearProjectError();
    }
    return response;
  }

  public static string GetSecurityKey()
  {
    return xHttp.StringBetween(ref xHttp.ResponseValue, "var SECURITYTOKEN = \"", "\";");
  }

  public static string StringBetween(ref string total, string first, string last)
  {
    long num = (long) checked (total.IndexOf(first) + first.Length + 1);
    return Strings.Trim(Strings.Mid(total, checked ((int) num), checked (total.Substring((int) num).IndexOf(last) + 1)));
  }
}
