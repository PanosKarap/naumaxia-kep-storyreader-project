namespace OmadikhErgasia
{
    partial class CategorySave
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategorySave));
            this.categories_comboBox = new System.Windows.Forms.ComboBox();
            this.newCategory_textBox = new System.Windows.Forms.TextBox();
            this.newCategory_label = new System.Windows.Forms.Label();
            this.save_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // categories_comboBox
            // 
            this.categories_comboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.categories_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categories_comboBox.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.categories_comboBox.FormattingEnabled = true;
            this.categories_comboBox.Items.AddRange(new object[] {
            "Χωρίς Κατηγορία",
            "Μύθοι",
            "Δράμα",
            "Αστυνομικά",
            "Προσχολικής ηλικίας",
            "Φαντασίας"});
            this.categories_comboBox.Location = new System.Drawing.Point(114, 143);
            this.categories_comboBox.Name = "categories_comboBox";
            this.categories_comboBox.Size = new System.Drawing.Size(317, 30);
            this.categories_comboBox.TabIndex = 0;
            // 
            // newCategory_textBox
            // 
            this.newCategory_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newCategory_textBox.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.newCategory_textBox.Location = new System.Drawing.Point(114, 86);
            this.newCategory_textBox.Name = "newCategory_textBox";
            this.newCategory_textBox.Size = new System.Drawing.Size(317, 28);
            this.newCategory_textBox.TabIndex = 1;
            // 
            // newCategory_label
            // 
            this.newCategory_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newCategory_label.AutoSize = true;
            this.newCategory_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.newCategory_label.Location = new System.Drawing.Point(79, 39);
            this.newCategory_label.Name = "newCategory_label";
            this.newCategory_label.Size = new System.Drawing.Size(388, 44);
            this.newCategory_label.TabIndex = 2;
            this.newCategory_label.Text = "If you can\'t find the category you are looking for\r\nyou can add it here:";
            this.newCategory_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // save_button
            // 
            this.save_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.save_button.Font = new System.Drawing.Font("Castellar", 15.75F, System.Drawing.FontStyle.Bold);
            this.save_button.Image = ((System.Drawing.Image)(resources.GetObject("save_button.Image")));
            this.save_button.Location = new System.Drawing.Point(198, 227);
            this.save_button.Margin = new System.Windows.Forms.Padding(2);
            this.save_button.Name = "save_button";
            this.save_button.Size = new System.Drawing.Size(145, 42);
            this.save_button.TabIndex = 4;
            this.save_button.Text = "SAVE";
            this.save_button.UseVisualStyleBackColor = true;
            this.save_button.Click += new System.EventHandler(this.save_button_Click);
            // 
            // CategorySave
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Crimson;
            this.ClientSize = new System.Drawing.Size(546, 337);
            this.Controls.Add(this.save_button);
            this.Controls.Add(this.newCategory_label);
            this.Controls.Add(this.newCategory_textBox);
            this.Controls.Add(this.categories_comboBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CategorySave";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Αποθήκευση Ιστορίας";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox categories_comboBox;
        private System.Windows.Forms.TextBox newCategory_textBox;
        private System.Windows.Forms.Label newCategory_label;
        private System.Windows.Forms.Button save_button;
    }
}