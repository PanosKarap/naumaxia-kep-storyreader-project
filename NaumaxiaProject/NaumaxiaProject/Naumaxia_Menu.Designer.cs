namespace NaumaxiaProject
{
    partial class Naumaxia_Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Naumaxia_Menu));
            this.naumaxiaLogo_pictureBox = new System.Windows.Forms.PictureBox();
            this.play_button = new System.Windows.Forms.Button();
            this.statistics_button = new System.Windows.Forms.Button();
            this.playerName_label = new System.Windows.Forms.Label();
            this.playerName_textBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.naumaxiaLogo_pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // naumaxiaLogo_pictureBox
            // 
            this.naumaxiaLogo_pictureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.naumaxiaLogo_pictureBox.BackColor = System.Drawing.Color.Transparent;
            this.naumaxiaLogo_pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("naumaxiaLogo_pictureBox.Image")));
            this.naumaxiaLogo_pictureBox.Location = new System.Drawing.Point(196, 12);
            this.naumaxiaLogo_pictureBox.Name = "naumaxiaLogo_pictureBox";
            this.naumaxiaLogo_pictureBox.Size = new System.Drawing.Size(260, 262);
            this.naumaxiaLogo_pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.naumaxiaLogo_pictureBox.TabIndex = 0;
            this.naumaxiaLogo_pictureBox.TabStop = false;
            // 
            // play_button
            // 
            this.play_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.play_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5)))));
            this.play_button.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.play_button.FlatAppearance.BorderSize = 3;
            this.play_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(78)))), ((int)(((byte)(12)))));
            this.play_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(78)))), ((int)(((byte)(12)))));
            this.play_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.play_button.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.play_button.Location = new System.Drawing.Point(249, 348);
            this.play_button.Name = "play_button";
            this.play_button.Size = new System.Drawing.Size(154, 41);
            this.play_button.TabIndex = 3;
            this.play_button.Text = "ΕΝΑΡΞΗ";
            this.play_button.UseVisualStyleBackColor = false;
            this.play_button.Click += new System.EventHandler(this.play_button_Click);
            // 
            // statistics_button
            // 
            this.statistics_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.statistics_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5)))));
            this.statistics_button.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.statistics_button.FlatAppearance.BorderSize = 3;
            this.statistics_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(78)))), ((int)(((byte)(12)))));
            this.statistics_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(78)))), ((int)(((byte)(12)))));
            this.statistics_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.statistics_button.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.statistics_button.Location = new System.Drawing.Point(249, 395);
            this.statistics_button.Name = "statistics_button";
            this.statistics_button.Size = new System.Drawing.Size(154, 41);
            this.statistics_button.TabIndex = 2;
            this.statistics_button.Text = "ΣΤΑΤΙΣΤΙΚΑ";
            this.statistics_button.UseVisualStyleBackColor = false;
            this.statistics_button.Click += new System.EventHandler(this.statistics_button_Click);
            // 
            // playerName_label
            // 
            this.playerName_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playerName_label.AutoSize = true;
            this.playerName_label.BackColor = System.Drawing.Color.Black;
            this.playerName_label.Font = new System.Drawing.Font("Impact", 18F);
            this.playerName_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5)))));
            this.playerName_label.Location = new System.Drawing.Point(249, 283);
            this.playerName_label.Name = "playerName_label";
            this.playerName_label.Size = new System.Drawing.Size(154, 29);
            this.playerName_label.TabIndex = 4;
            this.playerName_label.Text = "ΟΝΟΜΑ ΠΑΙΚΤΗ";
            // 
            // playerName_textBox
            // 
            this.playerName_textBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playerName_textBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(63)))), ((int)(((byte)(5)))));
            this.playerName_textBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.playerName_textBox.Font = new System.Drawing.Font("Impact", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.playerName_textBox.Location = new System.Drawing.Point(249, 313);
            this.playerName_textBox.MaxLength = 25;
            this.playerName_textBox.Name = "playerName_textBox";
            this.playerName_textBox.Size = new System.Drawing.Size(154, 19);
            this.playerName_textBox.TabIndex = 1;
            // 
            // Naumaxia_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(636, 453);
            this.Controls.Add(this.playerName_textBox);
            this.Controls.Add(this.playerName_label);
            this.Controls.Add(this.statistics_button);
            this.Controls.Add(this.play_button);
            this.Controls.Add(this.naumaxiaLogo_pictureBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(652, 492);
            this.Name = "Naumaxia_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ναυμαχία";
            ((System.ComponentModel.ISupportInitialize)(this.naumaxiaLogo_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox naumaxiaLogo_pictureBox;
        private System.Windows.Forms.Button play_button;
        private System.Windows.Forms.Button statistics_button;
        private System.Windows.Forms.Label playerName_label;
        private System.Windows.Forms.TextBox playerName_textBox;
    }
}

