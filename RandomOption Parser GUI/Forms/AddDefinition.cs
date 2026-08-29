using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RandomOption_Parser_GUI {
    public partial class AddDefinition : Form {
        private static List<DSTItem> dstItems = DSTRetriever.RetrieveExistingDST();
        private List<Awake.Awakening> onMainFormAwakenings { get; set; }
        private int totalChancePercentage { get; set; }

        public AddDefinition(List<Awake.Awakening> MainFormAwakenings) {
            InitializeComponent();

            IEnumerable<string> MainFormAwakeningStrings = MainFormAwakenings.Select(a=>a.DEFINITION);
            dstItems = dstItems.Where(d => !MainFormAwakeningStrings.Contains(d.DST_CODE)).ToList();

            cmbDefinitions.Items.AddRange(dstItems.Select(d => d.DESCRIPTION).Distinct().OrderBy(d => d).ToArray());
            if (cmbDefinitions.Items.Count > 0)
                cmbDefinitions.SelectedIndex = 0;

            totalChancePercentage = MainFormAwakenings.Sum(a => a.CHANCE);
        }

        private void btnAddDefinition_Click(object sender, EventArgs e) {
            if (totalChancePercentage + numDefinitionChance.Value > 100) {
                MessageBox.Show("Total percentage of all items is above 100, please edit the chance.", "Total percentage above 100",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (numDefinitionChance.Value == 0) {
                MessageBox.Show("Chance cannot be zero, please edit the chance.", "Chance is zero",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
