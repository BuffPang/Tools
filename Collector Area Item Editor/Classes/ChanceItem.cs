using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Collector_Area_Item_Editor {
    public class ChanceItem {
        public FlyffItem FlyFFItem { get; private set; }
        public double Chance { get; private set; }

        public ChanceItem(FlyffItem item, double chance) {
            FlyFFItem = item;
            Chance = chance;
        }
    }
}
