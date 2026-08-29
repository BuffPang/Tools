using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;

namespace Collector_Area_Item_Editor {
    public partial class EditItem : Form {
        public ChanceItem ChanceItem { get; set; }

        public EditItem() {
            InitializeComponent();

            // Add FlyffItems to the ComboBox
            cmbItems.ValueMember = null;
            cmbItems.DisplayMember = "Name";
            cmbItems.DataSource = new BindingList<FlyffItem>(PropItem2Object.RetrieveFlyffItems().OrderBy(i => i.Name).ToList());
        }

        private void EditItem_Load(object sender, EventArgs e) {
            if (ChanceItem != null) {
                // Directly assigning ChanceItem.FlyffItem to the SelectedItem property does not work.
                cmbItems.SelectedItem = cmbItems.Items.Cast<FlyffItem>().First(f => f.Id == ChanceItem.FlyFFItem.Id);
                numPercentage.Value = Convert.ToDecimal(ChanceItem.Chance);
            }
        }
        private void cmbItems_TextChanged(object sender, EventArgs e) {
            if (cmbItems.SelectedItem != null) {
                FlyffItem item = cmbItems.SelectedItem as FlyffItem;
                if (!string.IsNullOrEmpty(item.Description) && !string.IsNullOrWhiteSpace(item.Description)) {
                    lblDescription.Text = item.Description;
                }
                else {
                    lblDescription.Text = "[None]";
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e) {
            if (cmbItems.SelectedItem != null && cmbItems.SelectedIndex != -1) {
                if (numPercentage.Value != 0) {
                    double totalPercentage = Program.mainForm.CalculateTotalPercentage() - this.ChanceItem.Chance;
                    if ((totalPercentage + Convert.ToDouble(numPercentage.Value)) <= 100) {
                        this.ChanceItem = new ChanceItem(cmbItems.SelectedItem as FlyffItem, Convert.ToDouble(numPercentage.Value));
                        this.DialogResult = DialogResult.OK;
                    }
                    else { // Total chance + item being added percentage above one hundred, not allowed
                        MessageBox.Show(string.Format("Total chance percentage of all items added up is above 100%, " +
                                                      "please edit the chance percentage.\n\nYou have {0}% left to add.", ((double)100 - totalPercentage)),
                                            "Total chance percentage too high", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else { // The chance is zero, which is not allowed. (setting minvalue is not user-friendly as it starts at 0.000001 and becomes 1.0000001)
                    MessageBox.Show("The chance is 0, make sure you edit the chance to a number above zero.",
                        "Chance is zero", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else { // No item selected
                MessageBox.Show("No item selected, please select one.", "No item selected");
            }
        }
    }
}
