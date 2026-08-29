namespace RandomOption_Parser_GUI {
    partial class MainForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.lvAwakeningTypes = new System.Windows.Forms.ListView();
            this.colAwakeningType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChance1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChance2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChance3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDefinitions = new System.Windows.Forms.ListView();
            this.colDefinition = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDefinitionChance = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsDefinition = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmAddNewDefinition = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDeleteDefinition = new System.Windows.Forms.ToolStripMenuItem();
            this.cmbDefinitions = new System.Windows.Forms.ComboBox();
            this.btnApplyDefinition = new System.Windows.Forms.Button();
            this.lvAwakeningItems = new System.Windows.Forms.ListView();
            this.colAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChance = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsAwakeningItems = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmAddItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
            this.numAwakeningItemAmount = new System.Windows.Forms.NumericUpDown();
            this.numAwakeningItemChance = new System.Windows.Forms.NumericUpDown();
            this.btnApplyAwakeningItem = new System.Windows.Forms.Button();
            this.numDefinitionChance = new System.Windows.Forms.NumericUpDown();
            this.lblAwakeningType = new System.Windows.Forms.Label();
            this.numAwakeningTypeChance1 = new System.Windows.Forms.NumericUpDown();
            this.numAwakeningTypeChance2 = new System.Windows.Forms.NumericUpDown();
            this.numAwakeningTypeChance3 = new System.Windows.Forms.NumericUpDown();
            this.btnApplyAwakeningTypeChances = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnExportSave = new System.Windows.Forms.Button();
            this.cmsDefinition.SuspendLayout();
            this.cmsAwakeningItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemChance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDefinitionChance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance3)).BeginInit();
            this.SuspendLayout();
            // 
            // lvAwakeningTypes
            // 
            this.lvAwakeningTypes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAwakeningType,
            this.colChance1,
            this.colChance2,
            this.colChance3});
            this.lvAwakeningTypes.FullRowSelect = true;
            this.lvAwakeningTypes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvAwakeningTypes.HideSelection = false;
            this.lvAwakeningTypes.Location = new System.Drawing.Point(12, 12);
            this.lvAwakeningTypes.MultiSelect = false;
            this.lvAwakeningTypes.Name = "lvAwakeningTypes";
            this.lvAwakeningTypes.Size = new System.Drawing.Size(415, 132);
            this.lvAwakeningTypes.TabIndex = 0;
            this.lvAwakeningTypes.UseCompatibleStateImageBehavior = false;
            this.lvAwakeningTypes.View = System.Windows.Forms.View.Details;
            this.lvAwakeningTypes.SelectedIndexChanged += new System.EventHandler(this.lvAwakeningTypes_SelectedIndexChanged);
            // 
            // colAwakeningType
            // 
            this.colAwakeningType.Text = "Awakening Type";
            this.colAwakeningType.Width = 133;
            // 
            // colChance1
            // 
            this.colChance1.Text = "1st Chance (%)";
            this.colChance1.Width = 89;
            // 
            // colChance2
            // 
            this.colChance2.Text = "2nd Chance (%)";
            this.colChance2.Width = 97;
            // 
            // colChance3
            // 
            this.colChance3.Text = "3rd Chance (%)";
            this.colChance3.Width = 91;
            // 
            // lvDefinitions
            // 
            this.lvDefinitions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDefinition,
            this.colDefinitionChance});
            this.lvDefinitions.ContextMenuStrip = this.cmsDefinition;
            this.lvDefinitions.FullRowSelect = true;
            this.lvDefinitions.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDefinitions.HideSelection = false;
            this.lvDefinitions.Location = new System.Drawing.Point(12, 179);
            this.lvDefinitions.MultiSelect = false;
            this.lvDefinitions.Name = "lvDefinitions";
            this.lvDefinitions.Size = new System.Drawing.Size(415, 245);
            this.lvDefinitions.TabIndex = 1;
            this.lvDefinitions.UseCompatibleStateImageBehavior = false;
            this.lvDefinitions.View = System.Windows.Forms.View.Details;
            this.lvDefinitions.SelectedIndexChanged += new System.EventHandler(this.lvDefinitions_SelectedIndexChanged);
            // 
            // colDefinition
            // 
            this.colDefinition.Text = "Definition";
            this.colDefinition.Width = 336;
            // 
            // colDefinitionChance
            // 
            this.colDefinitionChance.Text = "Chance";
            this.colDefinitionChance.Width = 53;
            // 
            // cmsDefinition
            // 
            this.cmsDefinition.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmAddNewDefinition,
            this.tsmDeleteDefinition});
            this.cmsDefinition.Name = "cmsDefinition";
            this.cmsDefinition.Size = new System.Drawing.Size(218, 48);
            // 
            // tsmAddNewDefinition
            // 
            this.tsmAddNewDefinition.Image = global::RandomOption_Parser_GUI.Properties.Resources.add;
            this.tsmAddNewDefinition.Name = "tsmAddNewDefinition";
            this.tsmAddNewDefinition.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.tsmAddNewDefinition.Size = new System.Drawing.Size(217, 22);
            this.tsmAddNewDefinition.Text = "Add new definition";
            this.tsmAddNewDefinition.Click += new System.EventHandler(this.tsmAddNewDefinition_Click);
            // 
            // tsmDeleteDefinition
            // 
            this.tsmDeleteDefinition.Image = global::RandomOption_Parser_GUI.Properties.Resources.delete;
            this.tsmDeleteDefinition.Name = "tsmDeleteDefinition";
            this.tsmDeleteDefinition.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.tsmDeleteDefinition.Size = new System.Drawing.Size(217, 22);
            this.tsmDeleteDefinition.Text = "Delete definition";
            this.tsmDeleteDefinition.Click += new System.EventHandler(this.tsmDeleteDefinition_Click);
            // 
            // cmbDefinitions
            // 
            this.cmbDefinitions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefinitions.Enabled = false;
            this.cmbDefinitions.FormattingEnabled = true;
            this.cmbDefinitions.IntegralHeight = false;
            this.cmbDefinitions.Location = new System.Drawing.Point(12, 430);
            this.cmbDefinitions.MaxDropDownItems = 20;
            this.cmbDefinitions.Name = "cmbDefinitions";
            this.cmbDefinitions.Size = new System.Drawing.Size(274, 22);
            this.cmbDefinitions.TabIndex = 2;
            // 
            // btnApplyDefinition
            // 
            this.btnApplyDefinition.Enabled = false;
            this.btnApplyDefinition.Location = new System.Drawing.Point(352, 430);
            this.btnApplyDefinition.Name = "btnApplyDefinition";
            this.btnApplyDefinition.Size = new System.Drawing.Size(75, 23);
            this.btnApplyDefinition.TabIndex = 3;
            this.btnApplyDefinition.Text = "Apply";
            this.btnApplyDefinition.UseVisualStyleBackColor = true;
            this.btnApplyDefinition.Click += new System.EventHandler(this.btnApplyDefinition_Click);
            // 
            // lvAwakeningItems
            // 
            this.lvAwakeningItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAmount,
            this.colChance});
            this.lvAwakeningItems.ContextMenuStrip = this.cmsAwakeningItems;
            this.lvAwakeningItems.FullRowSelect = true;
            this.lvAwakeningItems.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvAwakeningItems.HideSelection = false;
            this.lvAwakeningItems.Location = new System.Drawing.Point(12, 458);
            this.lvAwakeningItems.MultiSelect = false;
            this.lvAwakeningItems.Name = "lvAwakeningItems";
            this.lvAwakeningItems.Size = new System.Drawing.Size(415, 186);
            this.lvAwakeningItems.TabIndex = 4;
            this.lvAwakeningItems.UseCompatibleStateImageBehavior = false;
            this.lvAwakeningItems.View = System.Windows.Forms.View.Details;
            this.lvAwakeningItems.SelectedIndexChanged += new System.EventHandler(this.lvAwakeningItems_SelectedIndexChanged);
            // 
            // colAmount
            // 
            this.colAmount.Text = "Amount";
            this.colAmount.Width = 96;
            // 
            // colChance
            // 
            this.colChance.Text = "Chance (%)";
            this.colChance.Width = 285;
            // 
            // cmsAwakeningItems
            // 
            this.cmsAwakeningItems.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmAddItem,
            this.tsmDeleteItem});
            this.cmsAwakeningItems.Name = "cmsAwakeningItems";
            this.cmsAwakeningItems.Size = new System.Drawing.Size(191, 48);
            // 
            // tsmAddItem
            // 
            this.tsmAddItem.Image = global::RandomOption_Parser_GUI.Properties.Resources.add;
            this.tsmAddItem.Name = "tsmAddItem";
            this.tsmAddItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.tsmAddItem.Size = new System.Drawing.Size(190, 22);
            this.tsmAddItem.Text = "Add new item";
            this.tsmAddItem.Click += new System.EventHandler(this.tsmAddItem_Click);
            // 
            // tsmDeleteItem
            // 
            this.tsmDeleteItem.Image = global::RandomOption_Parser_GUI.Properties.Resources.delete;
            this.tsmDeleteItem.Name = "tsmDeleteItem";
            this.tsmDeleteItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.tsmDeleteItem.Size = new System.Drawing.Size(190, 22);
            this.tsmDeleteItem.Text = "Delete item";
            this.tsmDeleteItem.Click += new System.EventHandler(this.tsmDeleteItem_Click);
            // 
            // numAwakeningItemAmount
            // 
            this.numAwakeningItemAmount.Enabled = false;
            this.numAwakeningItemAmount.Location = new System.Drawing.Point(12, 650);
            this.numAwakeningItemAmount.Maximum = new decimal(new int[] {
            511,
            0,
            0,
            0});
            this.numAwakeningItemAmount.Minimum = new decimal(new int[] {
            511,
            0,
            0,
            -2147483648});
            this.numAwakeningItemAmount.Name = "numAwakeningItemAmount";
            this.numAwakeningItemAmount.Size = new System.Drawing.Size(99, 20);
            this.numAwakeningItemAmount.TabIndex = 5;
            // 
            // numAwakeningItemChance
            // 
            this.numAwakeningItemChance.DecimalPlaces = 7;
            this.numAwakeningItemChance.Enabled = false;
            this.numAwakeningItemChance.Location = new System.Drawing.Point(117, 650);
            this.numAwakeningItemChance.Name = "numAwakeningItemChance";
            this.numAwakeningItemChance.Size = new System.Drawing.Size(229, 20);
            this.numAwakeningItemChance.TabIndex = 6;
            // 
            // btnApplyAwakeningItem
            // 
            this.btnApplyAwakeningItem.Enabled = false;
            this.btnApplyAwakeningItem.Location = new System.Drawing.Point(352, 648);
            this.btnApplyAwakeningItem.Name = "btnApplyAwakeningItem";
            this.btnApplyAwakeningItem.Size = new System.Drawing.Size(75, 23);
            this.btnApplyAwakeningItem.TabIndex = 7;
            this.btnApplyAwakeningItem.Text = "Apply";
            this.btnApplyAwakeningItem.UseVisualStyleBackColor = true;
            this.btnApplyAwakeningItem.Click += new System.EventHandler(this.btnApplyAwakeningItem_Click);
            // 
            // numDefinitionChance
            // 
            this.numDefinitionChance.Enabled = false;
            this.numDefinitionChance.Location = new System.Drawing.Point(292, 431);
            this.numDefinitionChance.Name = "numDefinitionChance";
            this.numDefinitionChance.Size = new System.Drawing.Size(53, 20);
            this.numDefinitionChance.TabIndex = 8;
            // 
            // lblAwakeningType
            // 
            this.lblAwakeningType.AutoSize = true;
            this.lblAwakeningType.Location = new System.Drawing.Point(12, 156);
            this.lblAwakeningType.Name = "lblAwakeningType";
            this.lblAwakeningType.Size = new System.Drawing.Size(45, 14);
            this.lblAwakeningType.TabIndex = 9;
            this.lblAwakeningType.Text = "Type: ...";
            // 
            // numAwakeningTypeChance1
            // 
            this.numAwakeningTypeChance1.Enabled = false;
            this.numAwakeningTypeChance1.Location = new System.Drawing.Point(176, 153);
            this.numAwakeningTypeChance1.Name = "numAwakeningTypeChance1";
            this.numAwakeningTypeChance1.Size = new System.Drawing.Size(52, 20);
            this.numAwakeningTypeChance1.TabIndex = 10;
            // 
            // numAwakeningTypeChance2
            // 
            this.numAwakeningTypeChance2.Enabled = false;
            this.numAwakeningTypeChance2.Location = new System.Drawing.Point(234, 153);
            this.numAwakeningTypeChance2.Name = "numAwakeningTypeChance2";
            this.numAwakeningTypeChance2.Size = new System.Drawing.Size(52, 20);
            this.numAwakeningTypeChance2.TabIndex = 11;
            // 
            // numAwakeningTypeChance3
            // 
            this.numAwakeningTypeChance3.Enabled = false;
            this.numAwakeningTypeChance3.Location = new System.Drawing.Point(292, 153);
            this.numAwakeningTypeChance3.Name = "numAwakeningTypeChance3";
            this.numAwakeningTypeChance3.Size = new System.Drawing.Size(52, 20);
            this.numAwakeningTypeChance3.TabIndex = 12;
            // 
            // btnApplyAwakeningTypeChances
            // 
            this.btnApplyAwakeningTypeChances.Enabled = false;
            this.btnApplyAwakeningTypeChances.Location = new System.Drawing.Point(352, 150);
            this.btnApplyAwakeningTypeChances.Name = "btnApplyAwakeningTypeChances";
            this.btnApplyAwakeningTypeChances.Size = new System.Drawing.Size(75, 23);
            this.btnApplyAwakeningTypeChances.TabIndex = 13;
            this.btnApplyAwakeningTypeChances.Text = "Apply";
            this.btnApplyAwakeningTypeChances.UseVisualStyleBackColor = true;
            this.btnApplyAwakeningTypeChances.Click += new System.EventHandler(this.btnApplyAwakeningTypeChances_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 683);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 14;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnExportSave
            // 
            this.btnExportSave.Location = new System.Drawing.Point(93, 683);
            this.btnExportSave.Name = "btnExportSave";
            this.btnExportSave.Size = new System.Drawing.Size(87, 23);
            this.btnExportSave.TabIndex = 15;
            this.btnExportSave.Text = "Export/Save";
            this.btnExportSave.UseVisualStyleBackColor = true;
            this.btnExportSave.Click += new System.EventHandler(this.btnExportSave_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 716);
            this.Controls.Add(this.btnApplyAwakeningTypeChances);
            this.Controls.Add(this.numAwakeningTypeChance3);
            this.Controls.Add(this.btnExportSave);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.numAwakeningTypeChance2);
            this.Controls.Add(this.numAwakeningTypeChance1);
            this.Controls.Add(this.lblAwakeningType);
            this.Controls.Add(this.numDefinitionChance);
            this.Controls.Add(this.btnApplyAwakeningItem);
            this.Controls.Add(this.numAwakeningItemChance);
            this.Controls.Add(this.numAwakeningItemAmount);
            this.Controls.Add(this.lvAwakeningItems);
            this.Controls.Add(this.btnApplyDefinition);
            this.Controls.Add(this.cmbDefinitions);
            this.Controls.Add(this.lvDefinitions);
            this.Controls.Add(this.lvAwakeningTypes);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RandomOption Editor";
            this.cmsDefinition.ResumeLayout(false);
            this.cmsAwakeningItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemChance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDefinitionChance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningTypeChance3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvAwakeningTypes;
        private System.Windows.Forms.ColumnHeader colAwakeningType;
        private System.Windows.Forms.ListView lvDefinitions;
        private System.Windows.Forms.ColumnHeader colDefinition;
        private System.Windows.Forms.ComboBox cmbDefinitions;
        private System.Windows.Forms.Button btnApplyDefinition;
        private System.Windows.Forms.ListView lvAwakeningItems;
        private System.Windows.Forms.ColumnHeader colAmount;
        private System.Windows.Forms.ColumnHeader colChance;
        private System.Windows.Forms.NumericUpDown numAwakeningItemAmount;
        private System.Windows.Forms.NumericUpDown numAwakeningItemChance;
        private System.Windows.Forms.Button btnApplyAwakeningItem;
        private System.Windows.Forms.ColumnHeader colChance1;
        private System.Windows.Forms.ColumnHeader colChance2;
        private System.Windows.Forms.ColumnHeader colChance3;
        private System.Windows.Forms.ColumnHeader colDefinitionChance;
        private System.Windows.Forms.NumericUpDown numDefinitionChance;
        private System.Windows.Forms.Label lblAwakeningType;
        private System.Windows.Forms.NumericUpDown numAwakeningTypeChance1;
        private System.Windows.Forms.NumericUpDown numAwakeningTypeChance2;
        private System.Windows.Forms.NumericUpDown numAwakeningTypeChance3;
        private System.Windows.Forms.Button btnApplyAwakeningTypeChances;
        private System.Windows.Forms.ContextMenuStrip cmsDefinition;
        private System.Windows.Forms.ToolStripMenuItem tsmAddNewDefinition;
        private System.Windows.Forms.ToolStripMenuItem tsmDeleteDefinition;
        private System.Windows.Forms.ContextMenuStrip cmsAwakeningItems;
        private System.Windows.Forms.ToolStripMenuItem tsmAddItem;
        private System.Windows.Forms.ToolStripMenuItem tsmDeleteItem;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnExportSave;




    }
}

