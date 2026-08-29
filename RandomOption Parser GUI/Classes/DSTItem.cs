using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RandomOption_Parser_GUI {
    class DSTItem {
        public string DST_CODE { get; private set; }
        public string DESCRIPTION { get; private set; }

        public DSTItem(string dst_code, string description) {
            DST_CODE = dst_code.Trim();
            DESCRIPTION = description.Trim();
        }
    }
}
