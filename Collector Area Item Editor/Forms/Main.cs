// Created by CaptainBri / Maples (LeetCoders.org, RageZone.com)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace Collector_Area_Item_Editor {
    public partial class Main : Form {

        public Main() { InitializeComponent(); }

        private void cmsRightClickMenu_Opening(object sender, CancelEventArgs e) {
            // Disable edit/delete/clear items if there are zero items in the ListView.
            bool hasItems = lvCollectingItems.Items.Count == 0;
            cmsRightClickMenu.Items[1].Enabled = !hasItems;
            cmsRightClickMenu.Items[2].Enabled = !hasItems;
            cmsRightClickMenu.Items[3].Enabled = !hasItems;
        }
        private void RightClickHandler(object sender, EventArgs e) {
            // See which ToolStripMenuItem triggered the event
            switch ((sender as ToolStripMenuItem).Name.Replace("tsm", "")) {
                case "Add":
                    AddItem ai = new AddItem();
                    if (ai.ShowDialog() == DialogResult.OK) {
                        AddToCollectingField(ai.ChanceItem);
                    }
                    break;
                case "Edit":
                    if (lvCollectingItems.SelectedItems.Count > 0) {
                        EditItem edit = new EditItem();
                        edit.ChanceItem = lvCollectingItems.SelectedItems[0].Tag as ChanceItem;
                        if (edit.ShowDialog() == DialogResult.OK) {
                            lvCollectingItems.SelectedItems[0].Tag = edit.ChanceItem;
                            lvCollectingItems.SelectedItems[0].Text = edit.ChanceItem.FlyFFItem.Name;
                            lvCollectingItems.SelectedItems[0].SubItems[1].Text = edit.ChanceItem.Chance.ToString();
                            lvCollectingItems.SelectedItems[0].ToolTipText = string.IsNullOrWhiteSpace(edit.ChanceItem.FlyFFItem.Description) ||
                                                                             string.IsNullOrEmpty(edit.ChanceItem.FlyFFItem.Description)
                                                                             ? "[No description]" : edit.ChanceItem.FlyFFItem.Description;
                        }
                    }
                    else
                        MessageBox.Show("Select an item first.", "Select an item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case "Delete":
                    if (lvCollectingItems.SelectedItems.Count > 0)
                        lvCollectingItems.SelectedItems[0].Remove();
                    else
                        MessageBox.Show("Select an item first.", "Select an item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case "Clear":
                    lvCollectingItems.Items.Clear();
                    break;
            }
            lblTotalPercentage.Text = CalculateTotalPercentage().ToString() + "%";
        }

        private void AddToCollectingField(ChanceItem item) {
            ListViewItem LvItem = new ListViewItem() {
                Tag = item,
                Text = item.FlyFFItem.Name,
                ToolTipText = string.IsNullOrWhiteSpace(item.FlyFFItem.Description) || string.IsNullOrEmpty(item.FlyFFItem.Description)
                                                                ? "[No description]" : item.FlyFFItem.Description
            };

            LvItem.SubItems.Add(new ListViewItem.ListViewSubItem() {
                Text = item.Chance.ToString()
            });

            lvCollectingItems.Items.Add(LvItem);

            lblTotalPercentage.Text = CalculateTotalPercentage().ToString() + "%";
        }
        public double CalculateTotalPercentage() {
            return lvCollectingItems.Items.Cast<ListViewItem>().Sum(lvi => (lvi.Tag as ChanceItem).Chance);
        }

        private void btnSaveFile_Click(object sender, EventArgs e) {
            if (lvCollectingItems.Items.Count > 0) {
                List<ChanceItem> items = lvCollectingItems.Items.Cast<ListViewItem>().Select(lvi => lvi.Tag as ChanceItem).ToList();
                if (PropItem2Object.SaveChanceItems(items)) {
                    MessageBox.Show("The items were successfully saved, thank you for using Collector Area Item Editor!",
                        "Successfully saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else {
                    MessageBox.Show("An error occured while saving the items, please try again.", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("There are no items to save, please add an item.", 
                    "No items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
        private void btnLoadFile_Click(object sender, EventArgs e) {
            lvCollectingItems.Items.Clear();
            foreach (ChanceItem item in PropItem2Object.RetrieveChanceItems().OrderByDescending(c=>c.Chance))
                AddToCollectingField(item);
        }
        private void btnOrderChance_Click(object sender, EventArgs e) {
            ListViewItem[] items = lvCollectingItems.Items.Cast<ListViewItem>()
                                   .OrderByDescending(lvi => (lvi.Tag as ChanceItem).Chance).ToArray();
            lvCollectingItems.BeginUpdate();
            lvCollectingItems.Items.Clear();
            lvCollectingItems.Items.AddRange(items);
            lvCollectingItems.EndUpdate();
        }
    }
}
