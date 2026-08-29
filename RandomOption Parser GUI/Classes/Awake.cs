using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows.Forms;

namespace RandomOption_Parser_GUI {
    public class Awake {
        public enum AwakeType { Awakening, Blessing, SystemPet, EatPet };
        public static string FILE_PATH = Environment.CurrentDirectory + "\\randomoption.inc";

        public AwakeType AWAKE_TYPE { get; private set; }
        public byte[] CHANCE { get; private set; }
        public List<Awakening> Awakenings { get; private set; }

        public Awake(AwakeType awakeType) {
            AWAKE_TYPE = awakeType;
            CHANCE = new byte[3];
            LoadAwakesAndChances();
        }
        public ListViewItem AsListViewItem() {
            ListViewItem item = new ListViewItem(this.AWAKE_TYPE.ToString());
            item.SubItems.Add(this.CHANCE[0].ToString());
            item.SubItems.Add(this.CHANCE[1].ToString());
            item.SubItems.Add(this.CHANCE[2].ToString());
            item.Tag = this;
            return item;
        }
        private void LoadAwakesAndChances() {
            string file_text = new Regex(AWAKE_TYPE.ToString() + @"(\t+|\s+)\d+(\t+|\s+)\d+(\t+|\s+)\d+(.*?)\n\}", RegexOptions.Singleline)
                                    .Match(File.ReadAllText(FILE_PATH, Encoding.UTF8)).Value;
            string[] firstline_split = Regex.Split(Regex.Match(file_text, AWAKE_TYPE.ToString() + @"\t+\d+\t+\d+(\t+|\s+)\d+").Value, @"(\t+|\s+)")
                                            .Where(line => !string.IsNullOrEmpty(line.Trim().Trim('\t'))).ToArray();
            CHANCE[0] = Convert.ToByte(firstline_split[1]);
            CHANCE[1] = Convert.ToByte(firstline_split[2]);
            CHANCE[2] = Convert.ToByte(firstline_split[3]);

            Awakenings = Regex.Matches(file_text, @"DST_\w(.*?)\s+\}", RegexOptions.Singleline).Cast<Match>()
                   .Select(match => {
                       string[] first_line_split = Regex.Match(match.Value, @"DST_\w+\s+?\t+\d+").Value.Split('\t');
                       string definition = first_line_split[0];
                       string chance = first_line_split[first_line_split.Length - 1];
                       List<Awakening.AwakeningItem> items = Regex.Matches(match.Value, @"(\+|-)?\d+\t\d+").Cast<Match>().Select(m => {
                           string[] split = m.Value.Split('\t');
                           return new Awakening.AwakeningItem(Convert.ToInt32(split[0]), Convert.ToDouble(split[1]) / 10000000);
                       }).ToList();
                       return new Awakening(definition, Convert.ToByte(chance), items);
                   }).ToList();
        }
        public override string ToString() {
            StringBuilder ret = new StringBuilder();
            ret.AppendFormat("{0}\t{1}\t{2}\t{3}", AWAKE_TYPE.ToString(), CHANCE[0], CHANCE[1], CHANCE[2]);
            ret.AppendLine();
            ret.AppendLine("{");

            foreach (Awakening awk in Awakenings) {
                ret.AppendLine(awk.ToString());
                foreach (Awakening.AwakeningItem awkItem in awk.ITEMS) {
                    ret.AppendLine(awkItem.ToString());
                }
                ret.AppendLine("\t}");
            }
            ret.AppendLine("}");

            return ret.ToString();
        }

        public class Awakening {
            public string DEFINITION { get; set; }
            public byte CHANCE { get; set; }
            public List<AwakeningItem> ITEMS { get; private set; }

            public Awakening(string definition, byte chance, List<AwakeningItem> items) {
                DEFINITION = definition.Trim();
                CHANCE = chance;
                ITEMS = items;
            }
            public Awakening(string definition, byte chance) : this(definition, chance, new List<AwakeningItem>()) { }
            public override string ToString() {
                return string.Format("\t{0}\t\t\t{1}{2}\t{3}", DEFINITION, CHANCE, Environment.NewLine, "{");
            }

            public class AwakeningItem {
                public int AMOUNT { get; set; }
                public double CHANCE { get; set; }

                public AwakeningItem(int amount, double chance) {
                    AMOUNT = amount;
                    CHANCE = chance;
                }
                public override string ToString() {
                    return string.Format("\t\t{0}\t{1}", AMOUNT, CHANCE * 10000000);
                }
            }
        }
    }
}
