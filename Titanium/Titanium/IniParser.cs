namespace Titanium
{
    using System;
    using System.Collections;
    using System.IO;
    using System.Runtime.InteropServices;

    public class IniParser
    {
        private string iniFilePath;
        private Hashtable keyPairs = new Hashtable();

        public IniParser(string iniPath)
        {
            TextReader reader = null;
            string str = null;
            string str2 = null;
            string[] strArray = null;
            this.iniFilePath = iniPath;
            if (!File.Exists(iniPath))
            {
                throw new FileNotFoundException("Cannot locate" + iniPath);
            }
            try
            {
                reader = new StreamReader(iniPath);
                for (str = reader.ReadLine(); str != null; str = reader.ReadLine())
                {
                    str = str.Trim().ToUpper();
                    if (str != "")
                    {
                        if (str.StartsWith("[") && str.EndsWith("]"))
                        {
                            str2 = str.Substring(1, str.Length - 2);
                        }
                        else
                        {
                            SectionPair pair;
                            strArray = str.Split(new char[] { '=' }, 2);
                            string str3 = null;
                            if (str2 == null)
                            {
                                str2 = "ROOT";
                            }
                            pair.Section = str2;
                            pair.Key = strArray[0];
                            if (strArray.Length > 1)
                            {
                                str3 = strArray[1];
                            }
                            this.keyPairs.Add(pair, str3);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                throw exception;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }

        public void AddSetting(string sectionName, string settingName)
        {
            this.AddSetting(sectionName, settingName, null);
        }

        public void AddSetting(string sectionName, string settingName, string settingValue)
        {
            SectionPair pair;
            pair.Section = sectionName.ToUpper();
            pair.Key = settingName.ToUpper();
            if (this.keyPairs.ContainsKey(pair))
            {
                this.keyPairs.Remove(pair);
            }
            this.keyPairs.Add(pair, settingValue);
        }

        public void DeleteSetting(string sectionName, string settingName)
        {
            SectionPair pair;
            pair.Section = sectionName.ToUpper();
            pair.Key = settingName.ToUpper();
            if (this.keyPairs.ContainsKey(pair))
            {
                this.keyPairs.Remove(pair);
            }
        }

        public string[] EnumSection(string sectionName)
        {
            ArrayList list = new ArrayList();
            foreach (SectionPair pair in this.keyPairs.Keys)
            {
                if (pair.Section == sectionName.ToUpper())
                {
                    list.Add(pair.Key);
                }
            }
            return (string[])list.ToArray(typeof(string));
        }

        public string GetSetting(string sectionName, string settingName)
        {
            SectionPair pair;
            pair.Section = sectionName.ToUpper();
            pair.Key = settingName.ToUpper();
            return (string)this.keyPairs[pair];
        }

        public void SaveSettings()
        {
            this.SaveSettings(this.iniFilePath);
        }

        public void SaveSettings(string newFilePath)
        {
            ArrayList list = new ArrayList();
            string str = "";
            string str2 = "";
            foreach (SectionPair pair in this.keyPairs.Keys)
            {
                if (!list.Contains(pair.Section))
                {
                    list.Add(pair.Section);
                }
            }
            foreach (string str3 in list)
            {
                str2 = str2 + "[" + str3 + "]\r\n";
                foreach (SectionPair pair in this.keyPairs.Keys)
                {
                    if (pair.Section == str3)
                    {
                        str = (string)this.keyPairs[pair];
                        if (str != null)
                        {
                            str = "=" + str;
                        }
                        str2 = str2 + pair.Key + str + "\r\n";
                    }
                }
                str2 = str2 + "\r\n";
            }
            try
            {
                TextWriter writer = new StreamWriter(newFilePath);
                writer.Write(str2);
                writer.Close();
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SectionPair
        {
            public string Section;
            public string Key;
        }
    }
}