namespace OmadikhErgasia
{
    partial class Delete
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Delete));
            this.delete_button = new System.Windows.Forms.Button();
            this.applicationType_comboBox = new System.Windows.Forms.ComboBox();
            this.applicationType_label = new System.Windows.Forms.Label();
            this.phone_label = new System.Windows.Forms.Label();
            this.phoneNumber_textBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // delete_button
            // 
            this.delete_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.delete_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(195)))), ((int)(((byte)(41)))));
            this.delete_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(231)))));
            this.delete_button.FlatAppearance.BorderSize = 2;
            this.delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_button.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.delete_button.ForeColor = System.Drawing.Color.White;
            this.delete_button.Location = new System.Drawing.Point(184, 123);
            this.delete_button.Name = "delete_button";
            this.delete_button.Size = new System.Drawing.Size(159, 43);
            this.delete_button.TabIndex = 26;
            this.delete_button.Text = "Διαγραφή";
            this.delete_button.UseVisualStyleBackColor = false;
            this.delete_button.Click += new System.EventHandler(this.delete_button_Click);
            // 
            // applicationType_comboBox
            // 
            this.applicationType_comboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.applicationType_comboBox.Cursor = System.Windows.Forms.Cursors.Default;
            this.applicationType_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.applicationType_comboBox.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.applicationType_comboBox.FormattingEnabled = true;
            this.applicationType_comboBox.IntegralHeight = false;
            this.applicationType_comboBox.Items.AddRange(new object[] {
            "Ανανέωση άδειας οδήγησης",
            "Απόσπασμα Ληξιαρχικής Πράξης Γάμου",
            "Απόσπασμα Ληξιαρχικής Πράξης Θανάτου",
            "Πιστοποιητικό γέννησης",
            "Πιστοποιητικό Ιθαγένειας",
            "Πιστοποιητικό μόνιμης κατοικίας",
            "Πιστοποιητικό οικογενειακής κατάστασης",
            "Υπεύθυνη δήλωση"});
            this.applicationType_comboBox.Location = new System.Drawing.Point(184, 72);
            this.applicationType_comboBox.Name = "applicationType_comboBox";
            this.applicationType_comboBox.Size = new System.Drawing.Size(302, 27);
            this.applicationType_comboBox.Sorted = true;
            this.applicationType_comboBox.TabIndex = 25;
            // 
            // applicationType_label
            // 
            this.applicationType_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.applicationType_label.AutoSize = true;
            this.applicationType_label.BackColor = System.Drawing.Color.Transparent;
            this.applicationType_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.applicationType_label.Location = new System.Drawing.Point(21, 73);
            this.applicationType_label.Name = "applicationType_label";
            this.applicationType_label.Size = new System.Drawing.Size(160, 26);
            this.applicationType_label.TabIndex = 24;
            this.applicationType_label.Text = "Είδος Αιτήματος:";
            // 
            // phone_label
            // 
            this.phone_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phone_label.AutoSize = true;
            this.phone_label.BackColor = System.Drawing.Color.Transparent;
            this.phone_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.phone_label.Location = new System.Drawing.Point(21, 28);
            this.phone_label.Name = "phone_label";
            this.phone_label.Size = new System.Drawing.Size(200, 26);
            this.phone_label.TabIndex = 23;
            this.phone_label.Text = "Αριθμός Τηλεφώνου:";
            // 
            // phoneNumber_textBox
            // 
            this.phoneNumber_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phoneNumber_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneNumber_textBox.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.phoneNumber_textBox.Location = new System.Drawing.Point(222, 26);
            this.phoneNumber_textBox.MaxLength = 40;
            this.phoneNumber_textBox.Name = "phoneNumber_textBox";
            this.phoneNumber_textBox.Size = new System.Drawing.Size(264, 31);
            this.phoneNumber_textBox.TabIndex = 22;
            this.phoneNumber_textBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.phoneNumber_textBox_KeyPress);
            // 
            // Delete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(518, 192);
            this.Controls.Add(this.delete_button);
            this.Controls.Add(this.applicationType_comboBox);
            this.Controls.Add(this.applicationType_label);
            this.Controls.Add(this.phone_label);
            this.Controls.Add(this.phoneNumber_textBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Delete";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Επαλήθευση Στοιχείων Αίτησης";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button delete_button;
        private System.Windows.Forms.ComboBox applicationType_comboBox;
        private System.Windows.Forms.Label applicationType_label;
        private System.Windows.Forms.Label phone_label;
        private System.Windows.Forms.TextBox phoneNumber_textBox;
    }
}