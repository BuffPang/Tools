// Written by Maples/CaptainBri from RageZone.com and LeetCoders.org
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

// Attack speed delen door 20 = aantal %
// Attack speed divide by 20 = amount in %

namespace RandomOption_Parser_GUI {
    public partial class MainForm : Form {
        private static List<DSTItem> dstItems = new List<DSTItem>();

        public MainForm() {
            InitializeComponent();
        }

        private void lvAwakeningTypes_SelectedIndexChanged(object sender, EventArgs e) {
            if (lvAwakeningTypes.SelectedItems.Count > 0) {
                Awake awk = (Awake)lvAwakeningTypes.SelectedItems[0].Tag;
                lblAwakeningType.Text = "Type: " + awk.AWAKE_TYPE.ToString();
                numAwakeningTypeChance1.Value = awk.CHANCE[0];
                numAwakeningTypeChance2.Value = awk.CHANCE[1];
                numAwakeningTypeChance3.Value = awk.CHANCE[2];

                numAwakeningTypeChance1.Enabled = true;
                numAwakeningTypeChance2.Enabled = true;
                numAwakeningTypeChance3.Enabled = true;

                btnApplyAwakeningTypeChances.Enabled = true;
                cmsDefinition.Enabled = true;

                lvAwakeningItems.Items.Clear();

                lvDefinitions.BeginUpdate();
                lvDefinitions.Items.Clear();
                foreach (Awake.Awakening dst in awk.Awakenings) {
                    ListViewItem item = new ListViewItem(dstItems.First(d => d.DST_CODE == dst.DEFINITION).DESCRIPTION);
                    item.SubItems.Add(dst.CHANCE.ToString());
                    item.Tag = dst;
                    lvDefinitions.Items.Add(item);
                }
                lvDefinitions.EndUpdate();
            }
            else {
                lblAwakeningType.Text = "Type: ...";
                numAwakeningTypeChance1.Value = 0;
                numAwakeningTypeChance2.Value = 0;
                numAwakeningTypeChance3.Value = 0;

                numAwakeningTypeChance1.Enabled = false;
                numAwakeningTypeChance2.Enabled = false;
                numAwakeningTypeChance3.Enabled = false;

                btnApplyAwakeningTypeChances.Enabled = false;
                cmsDefinition.Enabled = false;

                lvDefinitions.Items.Clear();
                lvAwakeningItems.Items.Clear();
            }

            numDefinitionChance.Value = 0;
            numDefinitionChance.Enabled = false;
            cmbDefinitions.Enabled = false;
            cmbDefinitions.SelectedIndex = -1;
            btnApplyDefinition.Enabled = false;

            numAwakeningItemAmount.Enabled = false;
            numAwakeningItemAmount.Value = 0;
            numAwakeningItemChance.Enabled = false;
            numAwakeningItemChance.Value = 0;
            btnApplyAwakeningItem.Enabled = false;
        }
        private void btnApplyAwakeningTypeChances_Click(object sender, EventArgs e) {
            decimal totalPercentage = numAwakeningTypeChance1.Value + numAwakeningTypeChance2.Value + numAwakeningTypeChance3.Value;
            if (totalPercentage > 100) {
                MessageBox.Show("The total percentage cannot be more than 100, please edit the percentages.", "Percentage over 100",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (totalPercentage < 100) {
                MessageBox.Show("The total percentage must exactly be 100, please edit the percentages.", "Percentage lower than 100",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                Awake awk = (Awake)lvAwakeningTypes.SelectedItems[0].Tag;
                awk.CHANCE[0] = Convert.ToByte(numAwakeningTypeChance1.Value);
                awk.CHANCE[1] = Convert.ToByte(numAwakeningTypeChance2.Value);
                awk.CHANCE[2] = Convert.ToByte(numAwakeningTypeChance3.Value);

                ListViewItem item = lvAwakeningTypes.SelectedItems[0];
                item.SubItems[1].Text = awk.CHANCE[0].ToString();
                item.SubItems[2].Text = awk.CHANCE[1].ToString();
                item.SubItems[3].Text = awk.CHANCE[2].ToString();
            }
        }

        private void lvDefinitions_SelectedIndexChanged(object sender, EventArgs e) {
            if (lvDefinitions.SelectedItems.Count > 0) {
                numDefinitionChance.Enabled = true;
                cmbDefinitions.Enabled = true;
                btnApplyDefinition.Enabled = true;

                ListViewItem item = lvDefinitions.SelectedItems[0];
                numDefinitionChance.Value = Convert.ToDecimal(item.SubItems[1].Text);
                cmbDefinitions.Text = item.Text;

                lvAwakeningItems.Items.Clear();
                Awake.Awakening awk = item.Tag as Awake.Awakening;
                foreach (Awake.Awakening.AwakeningItem awkItem in awk.ITEMS) {
                    ListViewItem lvItem = new ListViewItem(awkItem.AMOUNT.ToString());
                    lvItem.SubItems.Add(awkItem.CHANCE.ToString());
                    lvItem.Tag = awkItem;
                    lvAwakeningItems.Items.Add(lvItem);
                }
            }
            else {
                numDefinitionChance.Value = 0;
                numDefinitionChance.Enabled = false;

                cmbDefinitions.Enabled = false;
                cmbDefinitions.SelectedIndex = -1;

                btnApplyDefinition.Enabled = false;

                lvAwakeningItems.Items.Clear();

                numAwakeningItemAmount.Enabled = false;
                numAwakeningItemAmount.Value = 0;
                numAwakeningItemChance.Enabled = false;
                numAwakeningItemChance.Value = 0;
                btnApplyAwakeningItem.Enabled = false;
            }
        }
        private void btnApplyDefinition_Click(object sender, EventArgs e) {
            int allPercentage = (lvAwakeningTypes.SelectedItems[0].Tag as Awake).Awakenings.Sum(a => a.CHANCE);
            byte oldPercentage = (lvDefinitions.SelectedItems[0].Tag as Awake.Awakening).CHANCE;
            byte newPercentage = Convert.ToByte(numDefinitionChance.Value);

            int totalPercentage = (allPercentage - oldPercentage) + newPercentage;
            if (totalPercentage > 100) {
                MessageBox.Show("The total percentage of all items must be 100, please edit the percentages.", "Percentage higher than 100",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                Awake.Awakening awk = lvDefinitions.SelectedItems[0].Tag as Awake.Awakening;
                awk.CHANCE = newPercentage;
                awk.DEFINITION = dstItems.First(d => d.DESCRIPTION == cmbDefinitions.Text).DST_CODE;

                ListViewItem item = lvDefinitions.SelectedItems[0];
                item.Text = cmbDefinitions.Text;
                item.SubItems[1].Text = numDefinitionChance.Value.ToString();
            }
        }
        private void tsmAddNewDefinition_Click(object sender, EventArgs e) {
            int totalPercentage = (lvAwakeningTypes.SelectedItems[0].Tag as Awake).Awakenings.Sum(a => a.CHANCE);
            if (totalPercentage == 100) {
                MessageBox.Show("Total percentage is already 100, you cannot add anymore items.", "Total percentage 100",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                AddDefinition add = new AddDefinition((lvAwakeningTypes.SelectedItems[0].Tag as Awake).Awakenings);
                add.Location = lvDefinitions.PointToScreen(lvDefinitions.Location);

                if (add.ShowDialog() == DialogResult.OK) {
                    string dstDescription = add.cmbDefinitions.Text;
                    byte dstChance = Convert.ToByte(add.numDefinitionChance.Value);

                    string dstCode = dstItems.First(d => d.DESCRIPTION == dstDescription).DST_CODE;
                    Awake.Awakening awk = new Awake.Awakening(dstCode, dstChance);
                    (lvAwakeningTypes.SelectedItems[0].Tag as Awake).Awakenings.Add(awk);

                    ListViewItem item = new ListViewItem(dstDescription);
                    item.SubItems.Add(dstChance.ToString());
                    item.Tag = awk;
                    lvDefinitions.Items.Add(item);
                }
            }
        }
        private void tsmDeleteDefinition_Click(object sender, EventArgs e) {
            if (lvDefinitions.SelectedItems.Count > 0) {
                ListViewItem item = lvDefinitions.SelectedItems[0];
                Awake.Awakening awk = item.Tag as Awake.Awakening;
                Awake a = lvAwakeningTypes.SelectedItems[0].Tag as Awake;

                a.Awakenings.Remove(awk);
                item.Remove();
            }
        }

        private void lvAwakeningItems_SelectedIndexChanged(object sender, EventArgs e) {
            if (lvAwakeningItems.SelectedItems.Count > 0) {
                numAwakeningItemAmount.Enabled = true;
                numAwakeningItemChance.Enabled = true;
                btnApplyAwakeningItem.Enabled = true;

                Awake.Awakening.AwakeningItem item = lvAwakeningItems.SelectedItems[0].Tag as Awake.Awakening.AwakeningItem;
                numAwakeningItemAmount.Value = item.AMOUNT;
                numAwakeningItemChance.Value = Convert.ToDecimal(item.CHANCE);
            }
            else {
                numAwakeningItemAmount.Enabled = false;
                numAwakeningItemAmount.Value = 0;

                numAwakeningItemChance.Enabled = false;
                numAwakeningItemChance.Value = 0;

                btnApplyAwakeningItem.Enabled = false;
            }
        }
        private void btnApplyAwakeningItem_Click(object sender, EventArgs e) {
            Awake.Awakening awk = lvDefinitions.SelectedItems[0].Tag as Awake.Awakening;
            Awake.Awakening.AwakeningItem awkItem = lvAwakeningItems.SelectedItems[0].Tag as Awake.Awakening.AwakeningItem;
            double sumChances = awk.ITEMS.Sum(i => i.CHANCE);
            double oldChance = awkItem.CHANCE;
            double newChance = Convert.ToDouble(numAwakeningItemChance.Value);

            if ((sumChances - oldChance) + newChance > 100) {
                MessageBox.Show("The total percentage of all items must be 100, please edit the percentages.", "Percentage higher than 100",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                awkItem.AMOUNT = Convert.ToInt32(numAwakeningItemAmount.Value);
                awkItem.CHANCE = newChance;

                ListViewItem item = lvAwakeningItems.SelectedItems[0];
                item.Text = awkItem.AMOUNT.ToString();
                item.SubItems[1].Text = awkItem.CHANCE.ToString();
            }
        }
        private void tsmAddItem_Click(object sender, EventArgs e) {
            double totalPercentage = (lvDefinitions.SelectedItems[0].Tag as Awake.Awakening).ITEMS.Sum(a => a.CHANCE);
            totalPercentage = Convert.ToDouble(Decimal.Round(Convert.ToDecimal(totalPercentage), 7, MidpointRounding.AwayFromZero));
            if (totalPercentage == 100) {
                MessageBox.Show("Total percentage is already 100, you cannot add anymore items.", "Total percentage 100",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {
                AddAwakeningItem add = new AddAwakeningItem();
                add.Location = this.PointToScreen(lvAwakeningItems.Location);
                add.percentageLeftToAdd = Convert.ToDouble(Decimal.Round(Convert.ToDecimal(100 - totalPercentage), 7, MidpointRounding.AwayFromZero));

                if (add.ShowDialog() == DialogResult.OK) {
                    int amount = Convert.ToInt32(add.numAwakeningItemAmount.Value);
                    double chance = Convert.ToDouble(add.numAwakeningItemChance.Value);

                    Awake.Awakening.AwakeningItem awkItem = new Awake.Awakening.AwakeningItem(amount, chance);
                    (lvDefinitions.SelectedItems[0].Tag as Awake.Awakening).ITEMS.Add(awkItem);

                    ListViewItem item = new ListViewItem(amount.ToString());
                    item.SubItems.Add(chance.ToString());
                    item.Tag = awkItem;
                    lvAwakeningItems.Items.Add(item);
                }
            }
        }
        private void tsmDeleteItem_Click(object sender, EventArgs e) {
            if (lvAwakeningItems.SelectedItems.Count > 0) {
                ListViewItem item = lvAwakeningItems.SelectedItems[0];
                Awake.Awakening awk = lvDefinitions.SelectedItems[0].Tag as Awake.Awakening;
                Awake.Awakening.AwakeningItem awkItem = item.Tag as Awake.Awakening.AwakeningItem;
                awk.ITEMS.Remove(awkItem);
                item.Remove();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e) {
            try { // Dirty file_not_found catching
                foreach (Awake.AwakeType type in Enum.GetValues(typeof(Awake.AwakeType))) {
                    lvAwakeningTypes.Items.Add(new Awake(type).AsListViewItem());
                }

                dstItems = DSTRetriever.RetrieveExistingDST();
                cmbDefinitions.Items.AddRange(dstItems.Select(d => d.DESCRIPTION).Distinct().OrderBy(d => d).ToArray());
            }
            catch {
                MessageBox.Show("Cannot load the awakes. Make sure randomoption.inc and defineAttribute.h are in the same folder as the application",
                    "Cannot load awakes, file not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnExportSave_Click(object sender, EventArgs e) {
            string result = "";
            foreach (ListViewItem item in lvAwakeningTypes.Items) {
                result += (item.Tag as Awake).ToString() + Environment.NewLine;
            }

            SaveFileDialog d = new SaveFileDialog();
            d.FileName = "randomoption.inc";
            d.Filter = "Inc Files (*.inc)|*.inc";
            if (d.ShowDialog() == DialogResult.OK) {
                File.WriteAllText(d.FileName, result);
                MessageBox.Show("Exported successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
