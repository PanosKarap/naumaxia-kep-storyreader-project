using OmadikhErgasia.Properties;

namespace OmadikhErgasia
{
    partial class Insert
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Insert));
            this.fullName_textBox = new System.Windows.Forms.TextBox();
            this.email_textBox = new System.Windows.Forms.TextBox();
            this.phoneNumber_textBox = new System.Windows.Forms.TextBox();
            this.homeAddress_textBox = new System.Windows.Forms.TextBox();
            this.birthDate_dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.fullName_label = new System.Windows.Forms.Label();
            this.email_label = new System.Windows.Forms.Label();
            this.phone_label = new System.Windows.Forms.Label();
            this.birthDate_label = new System.Windows.Forms.Label();
            this.applicationType_label = new System.Windows.Forms.Label();
            this.homeAddress_label = new System.Windows.Forms.Label();
            this.send_button = new System.Windows.Forms.Button();
            this.kep_image = new System.Windows.Forms.PictureBox();
            this.application_label = new System.Windows.Forms.Label();
            this.applicationType_comboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.kep_image)).BeginInit();
            this.SuspendLayout();
            // 
            // fullName_textBox
            // 
            this.fullName_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.fullName_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fullName_textBox.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.fullName_textBox.Location = new System.Drawing.Point(346, 130);
            this.fullName_textBox.MaxLength = 40;
            this.fullName_textBox.Name = "fullName_textBox";
            this.fullName_textBox.Size = new System.Drawing.Size(297, 31);
            this.fullName_textBox.TabIndex = 0;
            this.fullName_textBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fullName_textBox_KeyPress);
            // 
            // email_textBox
            // 
            this.email_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.email_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.email_textBox.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.email_textBox.Location = new System.Drawing.Point(250, 165);
            this.email_textBox.MaxLength = 40;
            this.email_textBox.Name = "email_textBox";
            this.email_textBox.Size = new System.Drawing.Size(393, 31);
            this.email_textBox.TabIndex = 1;
            // 
            // phoneNumber_textBox
            // 
            this.phoneNumber_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phoneNumber_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneNumber_textBox.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.phoneNumber_textBox.Location = new System.Drawing.Point(379, 200);
            this.phoneNumber_textBox.MaxLength = 40;
            this.phoneNumber_textBox.Name = "phoneNumber_textBox";
            this.phoneNumber_textBox.Size = new System.Drawing.Size(264, 31);
            this.phoneNumber_textBox.TabIndex = 2;
            this.phoneNumber_textBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.phoneNumber_textBox_KeyPress);
            // 
            // homeAddress_textBox
            // 
            this.homeAddress_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.homeAddress_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homeAddress_textBox.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.homeAddress_textBox.Location = new System.Drawing.Point(383, 307);
            this.homeAddress_textBox.MaxLength = 40;
            this.homeAddress_textBox.Name = "homeAddress_textBox";
            this.homeAddress_textBox.Size = new System.Drawing.Size(261, 31);
            this.homeAddress_textBox.TabIndex = 5;
            // 
            // birthDate_dateTimePicker
            // 
            this.birthDate_dateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.birthDate_dateTimePicker.CalendarFont = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.birthDate_dateTimePicker.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.birthDate_dateTimePicker.Location = new System.Drawing.Point(392, 236);
            this.birthDate_dateTimePicker.Name = "birthDate_dateTimePicker";
            this.birthDate_dateTimePicker.Size = new System.Drawing.Size(252, 27);
            this.birthDate_dateTimePicker.TabIndex = 8;
            // 
            // fullName_label
            // 
            this.fullName_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.fullName_label.AutoSize = true;
            this.fullName_label.BackColor = System.Drawing.Color.Transparent;
            this.fullName_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.fullName_label.Location = new System.Drawing.Point(177, 133);
            this.fullName_label.Name = "fullName_label";
            this.fullName_label.Size = new System.Drawing.Size(167, 26);
            this.fullName_label.TabIndex = 9;
            this.fullName_label.Text = "Ονοματεπώνυμο:";
            // 
            // email_label
            // 
            this.email_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.email_label.AutoSize = true;
            this.email_label.BackColor = System.Drawing.Color.Transparent;
            this.email_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.email_label.Location = new System.Drawing.Point(180, 168);
            this.email_label.Name = "email_label";
            this.email_label.Size = new System.Drawing.Size(65, 26);
            this.email_label.TabIndex = 10;
            this.email_label.Text = "Email:";
            // 
            // phone_label
            // 
            this.phone_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phone_label.AutoSize = true;
            this.phone_label.BackColor = System.Drawing.Color.Transparent;
            this.phone_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.phone_label.Location = new System.Drawing.Point(179, 203);
            this.phone_label.Name = "phone_label";
            this.phone_label.Size = new System.Drawing.Size(200, 26);
            this.phone_label.TabIndex = 11;
            this.phone_label.Text = "Αριθμός Τηλεφώνου:";
            // 
            // birthDate_label
            // 
            this.birthDate_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.birthDate_label.AutoSize = true;
            this.birthDate_label.BackColor = System.Drawing.Color.Transparent;
            this.birthDate_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.birthDate_label.Location = new System.Drawing.Point(180, 236);
            this.birthDate_label.Name = "birthDate_label";
            this.birthDate_label.Size = new System.Drawing.Size(212, 26);
            this.birthDate_label.TabIndex = 12;
            this.birthDate_label.Text = "Ημερομηνία Γέννησης:";
            // 
            // applicationType_label
            // 
            this.applicationType_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.applicationType_label.AutoSize = true;
            this.applicationType_label.BackColor = System.Drawing.Color.Transparent;
            this.applicationType_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.applicationType_label.Location = new System.Drawing.Point(180, 273);
            this.applicationType_label.Name = "applicationType_label";
            this.applicationType_label.Size = new System.Drawing.Size(160, 26);
            this.applicationType_label.TabIndex = 13;
            this.applicationType_label.Text = "Είδος Αιτήματος:";
            // 
            // homeAddress_label
            // 
            this.homeAddress_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.homeAddress_label.AutoSize = true;
            this.homeAddress_label.BackColor = System.Drawing.Color.Transparent;
            this.homeAddress_label.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.homeAddress_label.Location = new System.Drawing.Point(180, 310);
            this.homeAddress_label.Name = "homeAddress_label";
            this.homeAddress_label.Size = new System.Drawing.Size(203, 26);
            this.homeAddress_label.TabIndex = 14;
            this.homeAddress_label.Text = "Διεύθυνση Κατοικίας:";
            // 
            // send_button
            // 
            this.send_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.send_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(195)))), ((int)(((byte)(41)))));
            this.send_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(231)))));
            this.send_button.FlatAppearance.BorderSize = 2;
            this.send_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.send_button.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.send_button.ForeColor = System.Drawing.Color.White;
            this.send_button.Location = new System.Drawing.Point(328, 370);
            this.send_button.Name = "send_button";
            this.send_button.Size = new System.Drawing.Size(159, 43);
            this.send_button.TabIndex = 15;
            this.send_button.Text = "Υποβολή";
            this.send_button.UseVisualStyleBackColor = false;
            this.send_button.Click += new System.EventHandler(this.send_button_Click);
            // 
            // kep_image
            // 
            this.kep_image.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.kep_image.Image = ((System.Drawing.Image)(resources.GetObject("kep_image.Image")));
            this.kep_image.Location = new System.Drawing.Point(228, 39);
            this.kep_image.Name = "kep_image";
            this.kep_image.Size = new System.Drawing.Size(78, 70);
            this.kep_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.kep_image.TabIndex = 16;
            this.kep_image.TabStop = false;
            // 
            // application_label
            // 
            this.application_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.application_label.AutoSize = true;
            this.application_label.Font = new System.Drawing.Font("Calibri", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.application_label.Location = new System.Drawing.Point(307, 51);
            this.application_label.Name = "application_label";
            this.application_label.Size = new System.Drawing.Size(281, 45);
            this.application_label.TabIndex = 17;
            this.application_label.Text = "ΕΚΔΟΣΗ ΑΙΤΗΣΗΣ";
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
            this.applicationType_comboBox.Location = new System.Drawing.Point(341, 270);
            this.applicationType_comboBox.Name = "applicationType_comboBox";
            this.applicationType_comboBox.Size = new System.Drawing.Size(302, 27);
            this.applicationType_comboBox.Sorted = true;
            this.applicationType_comboBox.TabIndex = 18;
            // 
            // Insert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.applicationType_comboBox);
            this.Controls.Add(this.application_label);
            this.Controls.Add(this.kep_image);
            this.Controls.Add(this.send_button);
            this.Controls.Add(this.homeAddress_label);
            this.Controls.Add(this.applicationType_label);
            this.Controls.Add(this.birthDate_label);
            this.Controls.Add(this.phone_label);
            this.Controls.Add(this.email_label);
            this.Controls.Add(this.fullName_label);
            this.Controls.Add(this.birthDate_dateTimePicker);
            this.Controls.Add(this.homeAddress_textBox);
            this.Controls.Add(this.phoneNumber_textBox);
            this.Controls.Add(this.email_textBox);
            this.Controls.Add(this.fullName_textBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Insert";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Έκδοση Αίτησης";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Insert_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.kep_image)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox fullName_textBox;
        private System.Windows.Forms.TextBox email_textBox;
        private System.Windows.Forms.TextBox phoneNumber_textBox;
        private System.Windows.Forms.TextBox homeAddress_textBox;
        private System.Windows.Forms.DateTimePicker birthDate_dateTimePicker;
        private System.Windows.Forms.Label fullName_label;
        private System.Windows.Forms.Label email_label;
        private System.Windows.Forms.Label phone_label;
        private System.Windows.Forms.Label birthDate_label;
        private System.Windows.Forms.Label applicationType_label;
        private System.Windows.Forms.Label homeAddress_label;
        private System.Windows.Forms.Button send_button;
        private System.Windows.Forms.PictureBox kep_image;
        private System.Windows.Forms.Label application_label;
        private System.Windows.Forms.ComboBox applicationType_comboBox;
    }
}