namespace RandomOption_Parser_GUI {
    partial class AddAwakeningItem {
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
            this.btnOK = new System.Windows.Forms.Button();
            this.numAwakeningItemChance = new System.Windows.Forms.NumericUpDown();
            this.numAwakeningItemAmount = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemChance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(193, 9);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 10;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // numAwakeningItemChance
            // 
            this.numAwakeningItemChance.DecimalPlaces = 7;
            this.numAwakeningItemChance.Location = new System.Drawing.Point(105, 12);
            this.numAwakeningItemChance.Name = "numAwakeningItemChance";
            this.numAwakeningItemChance.Size = new System.Drawing.Size(82, 20);
            this.numAwakeningItemChance.TabIndex = 9;
            // 
            // numAwakeningItemAmount
            // 
            this.numAwakeningItemAmount.Location = new System.Drawing.Point(12, 12);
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
            this.numAwakeningItemAmount.Size = new System.Drawing.Size(87, 20);
            this.numAwakeningItemAmount.TabIndex = 8;
            // 
            // AddAwakeningItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(275, 43);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.numAwakeningItemChance);
            this.Controls.Add(this.numAwakeningItemAmount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AddAwakeningItem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Add new AwakeningItem";
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemChance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAwakeningItemAmount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        public System.Windows.Forms.NumericUpDown numAwakeningItemChance;
        public System.Windows.Forms.NumericUpDown numAwakeningItemAmount;
    }
}