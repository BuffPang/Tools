namespace RandomOption_Parser_GUI {
    partial class AddDefinition {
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
            this.numDefinitionChance = new System.Windows.Forms.NumericUpDown();
            this.btnAddDefinition = new System.Windows.Forms.Button();
            this.cmbDefinitions = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numDefinitionChance)).BeginInit();
            this.SuspendLayout();
            // 
            // numDefinitionChance
            // 
            this.numDefinitionChance.Location = new System.Drawing.Point(292, 13);
            this.numDefinitionChance.Name = "numDefinitionChance";
            this.numDefinitionChance.Size = new System.Drawing.Size(53, 20);
            this.numDefinitionChance.TabIndex = 11;
            // 
            // btnAddDefinition
            // 
            this.btnAddDefinition.Location = new System.Drawing.Point(352, 12);
            this.btnAddDefinition.Name = "btnAddDefinition";
            this.btnAddDefinition.Size = new System.Drawing.Size(75, 23);
            this.btnAddDefinition.TabIndex = 10;
            this.btnAddDefinition.Text = "OK";
            this.btnAddDefinition.UseVisualStyleBackColor = true;
            this.btnAddDefinition.Click += new System.EventHandler(this.btnAddDefinition_Click);
            // 
            // cmbDefinitions
            // 
            this.cmbDefinitions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefinitions.FormattingEnabled = true;
            this.cmbDefinitions.IntegralHeight = false;
            this.cmbDefinitions.Location = new System.Drawing.Point(12, 12);
            this.cmbDefinitions.MaxDropDownItems = 20;
            this.cmbDefinitions.Name = "cmbDefinitions";
            this.cmbDefinitions.Size = new System.Drawing.Size(274, 21);
            this.cmbDefinitions.TabIndex = 9;
            // 
            // AddDefinition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 47);
            this.Controls.Add(this.numDefinitionChance);
            this.Controls.Add(this.btnAddDefinition);
            this.Controls.Add(this.cmbDefinitions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AddDefinition";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Add new definition";
            ((System.ComponentModel.ISupportInitialize)(this.numDefinitionChance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAddDefinition;
        public System.Windows.Forms.NumericUpDown numDefinitionChance;
        public System.Windows.Forms.ComboBox cmbDefinitions;
    }
}