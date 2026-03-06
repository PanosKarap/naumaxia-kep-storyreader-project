using System.Windows.Forms;

namespace OmadikhErgasia
{
    partial class Show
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Show));
            this.show_label = new System.Windows.Forms.Label();
            this.applications_richTextBox = new System.Windows.Forms.RichTextBox();
            this.search_label = new System.Windows.Forms.Label();
            this.phoneNumber_textBox = new System.Windows.Forms.TextBox();
            this.search_button = new System.Windows.Forms.Button();
            this.showAll_button = new System.Windows.Forms.Button();
            this.export_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // show_label
            // 
            this.show_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.show_label.AutoSize = true;
            this.show_label.Font = new System.Drawing.Font("Calibri", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.show_label.Location = new System.Drawing.Point(236, 16);
            this.show_label.Name = "show_label";
            this.show_label.Size = new System.Drawing.Size(343, 45);
            this.show_label.TabIndex = 19;
            this.show_label.Text = "ΠΡΟΒΟΛΗ ΑΙΤΗΣΕΩΝ";
            // 
            // applications_richTextBox
            // 
            this.applications_richTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.applications_richTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.applications_richTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.applications_richTextBox.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.applications_richTextBox.Location = new System.Drawing.Point(0, 80);
            this.applications_richTextBox.Name = "applications_richTextBox";
            this.applications_richTextBox.ReadOnly = true;
            this.applications_richTextBox.Size = new System.Drawing.Size(801, 370);
            this.applications_richTextBox.TabIndex = 20;
            this.applications_richTextBox.Text = "";
            // 
            // search_label
            // 
            this.search_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.search_label.AutoSize = true;
            this.search_label.BackColor = System.Drawing.Color.Transparent;
            this.search_label.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.search_label.Location = new System.Drawing.Point(26, 11);
            this.search_label.Name = "search_label";
            this.search_label.Size = new System.Drawing.Size(177, 19);
            this.search_label.TabIndex = 21;
            this.search_label.Text = "Αναζήτηση με τηλέφωνο";
            // 
            // phoneNumber_textBox
            // 
            this.phoneNumber_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.phoneNumber_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phoneNumber_textBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.phoneNumber_textBox.Location = new System.Drawing.Point(23, 39);
            this.phoneNumber_textBox.MaxLength = 40;
            this.phoneNumber_textBox.Name = "phoneNumber_textBox";
            this.phoneNumber_textBox.Size = new System.Drawing.Size(151, 26);
            this.phoneNumber_textBox.TabIndex = 19;
            this.phoneNumber_textBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.phoneNumber_textBox_KeyPress);
            // 
            // search_button
            // 
            this.search_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.search_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(195)))), ((int)(((byte)(41)))));
            this.search_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(231)))));
            this.search_button.FlatAppearance.BorderSize = 2;
            this.search_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.search_button.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.search_button.ForeColor = System.Drawing.Color.White;
            this.search_button.Image = ((System.Drawing.Image)(resources.GetObject("search_button.Image")));
            this.search_button.Location = new System.Drawing.Point(180, 39);
            this.search_button.Name = "search_button";
            this.search_button.Size = new System.Drawing.Size(26, 26);
            this.search_button.TabIndex = 23;
            this.search_button.UseVisualStyleBackColor = false;
            this.search_button.Click += new System.EventHandler(this.search_button_Click);
            // 
            // showAll_button
            // 
            this.showAll_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.showAll_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(195)))), ((int)(((byte)(41)))));
            this.showAll_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(231)))));
            this.showAll_button.FlatAppearance.BorderSize = 2;
            this.showAll_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.showAll_button.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.showAll_button.ForeColor = System.Drawing.Color.White;
            this.showAll_button.Location = new System.Drawing.Point(591, 18);
            this.showAll_button.Name = "showAll_button";
            this.showAll_button.Size = new System.Drawing.Size(85, 43);
            this.showAll_button.TabIndex = 24;
            this.showAll_button.Text = "Προβολή Όλων";
            this.showAll_button.UseVisualStyleBackColor = false;
            this.showAll_button.Click += new System.EventHandler(this.showAll_button_Click);
            // 
            // export_button
            // 
            this.export_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.export_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(195)))), ((int)(((byte)(41)))));
            this.export_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(166)))), ((int)(((byte)(231)))));
            this.export_button.FlatAppearance.BorderSize = 2;
            this.export_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.export_button.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.export_button.ForeColor = System.Drawing.Color.White;
            this.export_button.Location = new System.Drawing.Point(695, 18);
            this.export_button.Name = "export_button";
            this.export_button.Size = new System.Drawing.Size(85, 43);
            this.export_button.TabIndex = 25;
            this.export_button.Text = "Εξαγωγή";
            this.export_button.UseVisualStyleBackColor = false;
            this.export_button.Click += new System.EventHandler(this.export_button_Click);
            // 
            // Show
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.export_button);
            this.Controls.Add(this.showAll_button);
            this.Controls.Add(this.search_button);
            this.Controls.Add(this.phoneNumber_textBox);
            this.Controls.Add(this.search_label);
            this.Controls.Add(this.applications_richTextBox);
            this.Controls.Add(this.show_label);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Show";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Προβολή Αιτήσεων";
            this.Load += new System.EventHandler(this.Show_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label show_label;
        private System.Windows.Forms.RichTextBox applications_richTextBox;
        private Label search_label;
        private TextBox phoneNumber_textBox;
        private Button search_button;
        private Button showAll_button;
        private Button export_button;
    }
}