using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RandomOption_Parser_GUI {
    public partial class AddAwakeningItem : Form {
        public double percentageLeftToAdd { get; set; }

        public AddAwakeningItem() {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e) {
            if (numAwakeningItemAmount.Value == 0) {
                MessageBox.Show("Amount cannot be zero, must be either more or less (-1/+1)", "Amount is zero",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (numAwakeningItemChance.Value == 0) {
                MessageBox.Show("Chance cannot be zero, please edit the chance.", "Chance is zero",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Convert.ToDouble(numAwakeningItemChance.Value) > percentageLeftToAdd) {
                MessageBox.Show(string.Format("The total chance percentage cannot be over 100, please edit the percentage.\nYou have {0}% left to add.",
                                percentageLeftToAdd), "Total percentage over 100", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
