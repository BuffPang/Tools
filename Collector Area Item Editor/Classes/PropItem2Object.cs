using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows.Forms;

namespace Collector_Area_Item_Editor {
    public class PropItem2Object {
        public static IEnumerable<FlyffItem> RetrieveFlyffItems() {
            PROPITEM_TXT_FILE.FILE_PATH = Path.Combine(Environment.CurrentDirectory, "propItem.txt");
            PROPITEM_TXT_TXT_FILE.FILE_PATH = Path.Combine(Environment.CurrentDirectory, "propItem.txt.txt");

            // Join and combine to create a new FlyffItem.
            return from a in PROPITEM_TXT_FILE.Items()
                   join b in PROPITEM_TXT_TXT_FILE.Items() on a.ID equals b.ID
                   where !string.IsNullOrWhiteSpace(b.NAME) && !string.IsNullOrEmpty(b.NAME)
                   where b.NAME[0] <= 'z' // Filter out foreign languages (chinese)
                   select new FlyffItem(b.ID, b.NAME, b.DESCRIPTION, a.DEFINITION);
        }
        public static IEnumerable<ChanceItem> RetrieveChanceItems() {
            S_TXT_FILE.FILE_PATH = Path.Combine(Environment.CurrentDirectory, "s.txt");

            return from a in RetrieveFlyffItems()
                   join b in S_TXT_FILE.Items() on a.Definition equals b.DEFINITION
                   select new ChanceItem(a, b.CHANCE);
        }
        public static bool SaveChanceItems(List<ChanceItem> items) {
            return S_TXT_FILE.Save(items);
        }

        // Unused for now, might come handy later.
        public static void ExportToExcel(string filename) {
            StringBuilder builder = new StringBuilder();
            foreach (FlyffItem i in RetrieveFlyffItems())
                builder.AppendLine(string.Format("{0}\t{1}\t{2}\t{3}", i.Name, i.Description, i.Id, i.Definition));
            File.WriteAllText(filename, builder.ToString());
        }

        class S_TXT_FILE {
            public static string FILE_PATH;

            public static List<S_TXT_ITEM> Items() {
                if (File.Exists(FILE_PATH)) {
                    string result = Regex.Match(File.ReadAllText(FILE_PATH, Encoding.UTF8),
                                        @"\bCollecting_Item\b(.*?)\{(.*?)\}", RegexOptions.Singleline).Value;

                    // Filter out comments that start with "//" and can contain whitespace before the start of the comment.
                    string[] lines = result.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                    lines = lines.Where(sp => !Regex.IsMatch(sp, @"^\s*\/\/|^\s*\{|^\s*\}|^\bCollecting_Item\b")).ToArray();

                    // Converting lines to item-objects
                    return lines.Select(line => {
                        line = line.Replace("\t\t", "\t").Trim('\t', ' ');
                        string[] split = Regex.Split(line, @"\t|\s+"); // Split by a tab, or by any number of spaces 
                        // (spaces = when not formatted manually right by the user)
                        return new S_TXT_ITEM(split[0], Convert.ToDouble(split[1]) / 10000000);
                    }).ToList();
                }
                else {
                    MessageBox.Show("s.txt Not found. Please place it in the same directory as this application.",
                        "s.txt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<S_TXT_ITEM>();
                }

            }
            public static bool Save(List<ChanceItem> items) {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine("Collecting_Item");
                builder.AppendLine("{");

                foreach (ChanceItem item in items) {
                    builder.AppendLine(string.Format("\t{0}\t{1}", item.FlyFFItem.Definition, item.Chance * 10000000));
                }

                builder.AppendLine("}");

                string AllText = File.ReadAllText(FILE_PATH, Encoding.UTF8);
                string result = Regex.Match(AllText, @"\bCollecting_Item\b(.*?)\{(.*?)\}", RegexOptions.Singleline).Value;

                // Replace and update the file.
                AllText = AllText.Replace(result, builder.ToString());

                try {
                    File.WriteAllText(Path.Combine(Environment.CurrentDirectory, "s.txt"), AllText);
                    return true;
                }
                catch (Exception) {
                    return false;
                }
            }
        }
        class S_TXT_ITEM {
            public string DEFINITION { get; private set; }
            public double CHANCE { get; set; }

            public S_TXT_ITEM(string definition, double chance) {
                DEFINITION = definition.Trim();
                CHANCE = chance;
            }
        }

        class PROPITEM_TXT_FILE {
            public static string FILE_PATH;

            public static List<PROPITEM_TXT_ITEM> Items() {
                if (File.Exists(FILE_PATH)) {
                    string[] lines = File.ReadAllLines(FILE_PATH);
                    lines = lines.Where(line => Regex.IsMatch(line, @"^[1-9][0-9]?\t\bII_\w(.*?)\t\bIDS_PROPITEM_TXT")).ToArray();

                    return lines.Select(line => {
                        string[] split = line.Split('\t');
                        return new PROPITEM_TXT_ITEM(split[1], split[2]);
                    }).ToList();
                }
                else {
                    MessageBox.Show("propItem.txt Not found. Please place it in the same directory as this application.",
                        "propItem.txt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<PROPITEM_TXT_ITEM>();
                }
            }
        }
        class PROPITEM_TXT_ITEM {
            public string DEFINITION { get; private set; }
            public string ID { get; private set; }

            public PROPITEM_TXT_ITEM(string definition, string id) {
                DEFINITION = definition.Trim();
                ID = id.Trim();
            }
        }

        class PROPITEM_TXT_TXT_FILE {
            public static string FILE_PATH;

            public static List<PROPITEM_TXT_TXT_ITEM> Items() {
                if (File.Exists(FILE_PATH)) {
                    StreamReader reader = new StreamReader(FILE_PATH, Encoding.UTF8);
                    List<PROPITEM_TXT_TXT_ITEM> items = new List<PROPITEM_TXT_TXT_ITEM>();

                    while (!reader.EndOfStream) {
                        string idNameLine = reader.ReadLine(),
                               descriptionLine = reader.ReadLine();

                        string id = "",
                               name = "",
                               description = "";

                        string[] idNameLine_split = idNameLine.Split('\t'),
                                 descriptionLine_split = descriptionLine.Split('\t');

                        if (idNameLine_split.Length > 1) { // Exclude lines which have no name
                            id = idNameLine_split[0];
                            name = idNameLine_split[1];
                            if (descriptionLine_split.Length > 1)
                                description = descriptionLine_split[1];

                            items.Add(new PROPITEM_TXT_TXT_ITEM(id, name, description));
                        }
                    }

                    reader.Close();
                    return items;
                }
                else {
                    MessageBox.Show("propItem.txt.txt Not found. Please place it in the same directory as this application.",
                                            "propItem.txt.txt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<PROPITEM_TXT_TXT_ITEM>();
                }
            }
        }
        class PROPITEM_TXT_TXT_ITEM {
            public string ID { get; private set; }
            public string NAME { get; private set; }
            public string DESCRIPTION { get; private set; }

            public PROPITEM_TXT_TXT_ITEM(string id, string name, string description) {
                ID = id.Trim();
                NAME = name.Trim();
                DESCRIPTION = description.Trim();
            }
        }
    }
}
