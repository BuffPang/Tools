using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Collector_Area_Item_Editor {
    public class FlyffItem {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string Definition { get; private set; }

        public FlyffItem(string id, string name, string description, string definition) {
            Id = id.Trim();
            Name = name.Trim();
            Description = description.Trim();
            Definition = definition.Trim();
        }
    }
}
