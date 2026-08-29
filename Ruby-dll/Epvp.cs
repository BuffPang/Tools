using Microsoft.VisualBasic;

#nullable disable
namespace Ruby;

public class Epvp
{
  public static bool Login(string Username, string Password)
  {
    xHttp.ResponseValue = xHttp.GetResponse("http://www.elitepvpers.com/forum/login.php?do=login", $"vb_login_username={Username}&vb_login_password={Password}&cookieuser=1&s=&securitytoken=guest&do=login&vb_login_md5password=&vb_login_md5password_utf=");
    return Strings.InStr(xHttp.ResponseValue, "Thank you for logging in, " + Username) != 0;
  }

  public static string GetInfo(string Site, string InStr)
  {
    string response = xHttp.GetResponse(Site);
    return xHttp.StringBetween(ref response, $"[{InStr}]", $"[/{InStr}]");
  }
}
