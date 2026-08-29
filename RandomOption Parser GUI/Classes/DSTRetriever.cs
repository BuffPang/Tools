using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;

namespace RandomOption_Parser_GUI {
    class DSTRetriever {
        public static string DEFINE_ATTRIBUTE_PATH = Environment.CurrentDirectory + "\\defineAttribute.h";

        public static List<DSTItem> RetrieveExistingDST() {
            return (from all in RetrieveAllDST()
                    join file in RetrieveDSTFromFile() on all.DST_CODE equals file
                    select all).Distinct().ToList();
        }

        private static List<DSTItem> RetrieveAllDST() {
            return Properties.Resources.DSTwithDescription.Split(new string[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries)
                                                          .Select(line => {
                                                              string[] split = line.Split('|');
                                                              return new DSTItem(split[0], split[1]);
                                                          })
                                                          .Distinct()
                                                          .ToList();
        }
        private static List<string> RetrieveDSTFromFile() {
            return Regex.Matches(File.ReadAllText(DEFINE_ATTRIBUTE_PATH), @"DST_\w+")
                        .Cast<Match>()
                        .Select(m => m.Value)
                        .Distinct()
                        .ToList();
        }
    }
}
