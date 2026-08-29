namespace Titanium
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Windows.Forms;

    public static class Core
    {
        public static void CompressFile(string strPath)
        {
            FileStream stream;
        Label_0001:
            stream = null;
            try
            {
                stream = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
            catch
            {
                if (DialogResult.Retry != MessageBox.Show("Fichier " + strPath + " ne peu pas être compresser car il ets utiliser par un autre programe.", "Erreur de compression", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
                {
                    return;
                }
                goto Label_0001;
            }
            byte[] buffer = new byte[stream.Length];
            try
            {
                if (stream.Read(buffer, 0, buffer.Length) != buffer.Length)
                {
                    if (DialogResult.Retry != MessageBox.Show("Fichier " + strPath + " Impossible de le Lire.", "Erreur de compression", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
                    {
                        return;
                    }
                    goto Label_0001;
                }
            }
            finally
            {
                stream.Close();
            }
            MemoryStream stream2 = new MemoryStream();
            GZipStream stream3 = new GZipStream(stream2, CompressionMode.Compress, true);
            stream3.Write(buffer, 0, buffer.Length);
            stream3.Close();
            stream2.Position = 0L;
            byte[] buffer2 = new byte[stream2.Length];
            stream2.Read(buffer2, 0, buffer2.Length);
            stream2.Close();
        Label_00F7:;
            try
            {
                if (!VerifyDirectories(@"NeuroSpace\RESCLIENT\" + strPath))
                {
                    if (DialogResult.Retry != MessageBox.Show(@"Impossible de crée le dossier: NeuroSpace\RESCLIENT\" + GetDirectoryName(strPath), "Compression error", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
                    {
                        return;
                    }
                    goto Label_00F7;
                }
                File.WriteAllBytes(@"NeuroSpace\RESCLIENT\" + CutPath(strPath) + ".gz", buffer2);
            }
            catch
            {
                MessageBox.Show("Erreur !");
            }
        }

        public static string CreateList(List<string> lstFiles)
        {
            IniParser parser = new IniParser("config.ini");
            string setting = parser.GetSetting("Patch", "version");
            string str2 = parser.GetSetting("Location", "path");
            string str3 = "ver:" + setting + "\r\n " + str2 + "\r\n";
            for (int i = 0; i < lstFiles.Count; i++)
            {
                FileInfo info = new FileInfo(lstFiles[i]);
                if (!info.Exists)
                {
                    switch (MessageBox.Show("Fichier " + lstFiles[i] + " est introuvable.", "Fichier non trouvée", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
                    {
                        case DialogResult.Abort:
                            return "";

                        case DialogResult.Retry:
                        {
                            i--;
                            continue;
                        }
                        case DialogResult.Ignore:
                        {
                            continue;
                        }
                    }
                }
                string dateFormat = GetDateFormat(info.LastWriteTime);
                str3 = str3 + string.Format("{0} {1} {2}\r\n", dateFormat, info.Length.ToString().PadLeft(0x13, ' '), lstFiles[i]);
            }
            return str3;
        }

        public static string CutPath(string strPath)
        {
            strPath = strPath.Replace('/', '\\');
            if (strPath.IndexOf(Environment.CurrentDirectory) != -1)
            {
                strPath = strPath.Remove(strPath.IndexOf(Environment.CurrentDirectory), Environment.CurrentDirectory.Length);
            }
            return strPath;
        }

        public static string GetDateFormat(DateTime dt)
        {
            int hour = dt.Hour;
            string str = "a";
            if (hour > 12)
            {
                str = "p";
                hour -= 12;
            }
            return string.Format("{0:0000}-{1:00}-{2:00}  {3:00}:{4:00}{5}", new object[] { dt.Year, dt.Month, dt.Day, hour, dt.Minute, str });
        }

        public static string GetDirectoryName(string strPath)
        {
            strPath = CutPath(strPath);
            if ((strPath.IndexOf('\\') == -1) || (strPath == @"\"))
            {
                return ".";
            }
            string str = strPath.Substring(0, strPath.LastIndexOf('\\'));
            if (str.Trim().Length == 0)
            {
                return ".";
            }
            return str;
        }

        public static List<InitialFile> ReadList(string strList)
        {
            string[] strArray = strList.Split(new char[] { '\n' });
            List<InitialFile> list = new List<InitialFile>();
            for (int i = 0; i < strArray.Length; i++)
            {
                if ((((strArray[i].Length >= 40) && (strArray[i][4] == '-')) && ((strArray[i][7] == '-') && (strArray[i][14] == ':'))) && (strArray[i].ToLower().IndexOf("<dir>") == -1))
                {
                    InitialFile file2 = new InitialFile {
                        strTimestamp = strArray[i].Substring(0, "0000-00-00  00:00x".Length),
                        qwSize = long.Parse(strArray[i].Substring(0x12, 20).Trim()),
                        strPath = strArray[i].Substring(0x27).Trim()
                    };
                    InitialFile item = file2;
                    list.Add(item);
                }
            }
            return list;
        }

        public static string ReverseDateFormat(string p)
        {
            string[] strArray = p.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            string[] strArray2 = strArray[0].Split(new char[] { '-' });
            string[] strArray3 = strArray[1].Split(new char[] { ':' });
            if (strArray3[1][2] == 'p')
            {
                strArray3[0] = (int.Parse(strArray3[0].ToString()) + 12).ToString();
            }
            DateTime time = new DateTime(int.Parse(strArray2[0]), int.Parse(strArray2[1]), int.Parse(strArray2[2]), int.Parse(strArray3[0]), int.Parse(strArray3[1].Substring(0, 2)), 0);
            return time.ToString();
        }

        public static bool VerifyDirectories(string strPath)
        {
            if (Directory.Exists(GetDirectoryName(strPath)))
            {
                return true;
            }
            try
            {
                strPath = GetDirectoryName(strPath);
                string[] strArray = strPath.Split(new char[] { '\\' });
                string path = "";
                for (int i = 0; i < strArray.Length; i++)
                {
                    path = path + strArray[i] + @"\";
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

