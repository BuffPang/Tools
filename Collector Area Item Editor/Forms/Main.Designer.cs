namespace Collector_Area_Item_Editor
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.lvCollectingItems = new System.Windows.Forms.ListView();
            this.Item_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Item_Chance = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsRightClickMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmClear = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.lblTotalPercentage = new System.Windows.Forms.Label();
            this.btnOrderChance = new System.Windows.Forms.Button();
            this.cmsRightClickMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvCollectingItems
            // 
            this.lvCollectingItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvCollectingItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Item_Name,
            this.Item_Chance});
            this.lvCollectingItems.ContextMenuStrip = this.cmsRightClickMenu;
            this.lvCollectingItems.FullRowSelect = true;
            this.lvCollectingItems.GridLines = true;
            this.lvCollectingItems.Location = new System.Drawing.Point(13, 13);
            this.lvCollectingItems.MultiSelect = false;
            this.lvCollectingItems.Name = "lvCollectingItems";
            this.lvCollectingItems.ShowItemToolTips = true;
            this.lvCollectingItems.Size = new System.Drawing.Size(516, 441);
            this.lvCollectingItems.TabIndex = 4;
            this.lvCollectingItems.UseCompatibleStateImageBehavior = false;
            this.lvCollectingItems.View = System.Windows.Forms.View.Details;
            // 
            // Item_Name
            // 
            this.Item_Name.Text = "Item Name";
            this.Item_Name.Width = 338;
            // 
            // Item_Chance
            // 
            this.Item_Chance.Text = "Chance (%)";
            this.Item_Chance.Width = 156;
            // 
            // cmsRightClickMenu
            // 
            this.cmsRightClickMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmAdd,
            this.tsmEdit,
            this.tsmDelete,
            this.tsmClear});
            this.cmsRightClickMenu.Name = "contextMenuStrip1";
            this.cmsRightClickMenu.Size = new System.Drawing.Size(168, 114);
            this.cmsRightClickMenu.Opening += new System.ComponentModel.CancelEventHandler(this.cmsRightClickMenu_Opening);
            // 
            // tsmAdd
            // 
            this.tsmAdd.Image = global::Collector_Area_Item_Editor.Properties.Resources.add;
            this.tsmAdd.Name = "tsmAdd";
            this.tsmAdd.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.tsmAdd.Size = new System.Drawing.Size(167, 22);
            this.tsmAdd.Text = "&Add new item";
            this.tsmAdd.Click += new System.EventHandler(this.RightClickHandler);
            // 
            // tsmEdit
            // 
            this.tsmEdit.Image = global::Collector_Area_Item_Editor.Properties.Resources.page_white_edit;
            this.tsmEdit.Name = "tsmEdit";
            this.tsmEdit.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.tsmEdit.Size = new System.Drawing.Size(167, 22);
            this.tsmEdit.Text = "Edit item";
            this.tsmEdit.Click += new System.EventHandler(this.RightClickHandler);
            // 
            // tsmDelete
            // 
            this.tsmDelete.Image = global::Collector_Area_Item_Editor.Properties.Resources.delete;
            this.tsmDelete.Name = "tsmDelete";
            this.tsmDelete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.tsmDelete.Size = new System.Drawing.Size(167, 22);
            this.tsmDelete.Text = "Delete item";
            this.tsmDelete.Click += new System.EventHandler(this.RightClickHandler);
            // 
            // tsmClear
            // 
            this.tsmClear.Image = global::Collector_Area_Item_Editor.Properties.Resources.exclamation;
            this.tsmClear.Name = "tsmClear";
            this.tsmClear.Size = new System.Drawing.Size(167, 22);
            this.tsmClear.Text = "Clear all";
            this.tsmClear.Click += new System.EventHandler(this.RightClickHandler);
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadFile.Location = new System.Drawing.Point(13, 460);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(75, 25);
            this.btnLoadFile.TabIndex = 5;
            this.btnLoadFile.Text = "Load File";
            this.btnLoadFile.UseVisualStyleBackColor = true;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveFile.Location = new System.Drawing.Point(94, 460);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(75, 25);
            this.btnSaveFile.TabIndex = 6;
            this.btnSaveFile.Text = "Save File";
            this.btnSaveFile.UseVisualStyleBackColor = true;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // lblPercentage
            // 
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentage.Location = new System.Drawing.Point(353, 465);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(102, 14);
            this.lblPercentage.TabIndex = 7;
            this.lblPercentage.Text = "Total Percentage:";
            // 
            // lblTotalPercentage
            // 
            this.lblTotalPercentage.AutoSize = true;
            this.lblTotalPercentage.Location = new System.Drawing.Point(451, 465);
            this.lblTotalPercentage.Name = "lblTotalPercentage";
            this.lblTotalPercentage.Size = new System.Drawing.Size(29, 14);
            this.lblTotalPercentage.TabIndex = 8;
            this.lblTotalPercentage.Text = "... %";
            // 
            // btnOrderChance
            // 
            this.btnOrderChance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderChance.Location = new System.Drawing.Point(175, 460);
            this.btnOrderChance.Name = "btnOrderChance";
            this.btnOrderChance.Size = new System.Drawing.Size(77, 25);
            this.btnOrderChance.TabIndex = 9;
            this.btnOrderChance.Text = "Re-order";
            this.btnOrderChance.UseVisualStyleBackColor = true;
            this.btnOrderChance.Click += new System.EventHandler(this.btnOrderChance_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 492);
            this.Controls.Add(this.btnOrderChance);
            this.Controls.Add(this.lvCollectingItems);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.lblTotalPercentage);
            this.Controls.Add(this.lblPercentage);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main";
            this.Text = "FlyFF Collecting Field Item Editor";
            this.cmsRightClickMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader Item_Name;
        private System.Windows.Forms.ColumnHeader Item_Chance;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.ContextMenuStrip cmsRightClickMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmAdd;
        private System.Windows.Forms.ToolStripMenuItem tsmEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmDelete;
        private System.Windows.Forms.ToolStripMenuItem tsmClear;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.Label lblTotalPercentage;
        private System.Windows.Forms.ListView lvCollectingItems;
        private System.Windows.Forms.Button btnOrderChance;
    }
}

