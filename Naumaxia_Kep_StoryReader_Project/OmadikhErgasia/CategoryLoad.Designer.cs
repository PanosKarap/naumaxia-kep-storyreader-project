namespace OmadikhErgasia
{
    partial class CategoryLoad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategoryLoad));
            this.categories_comboBox = new System.Windows.Forms.ComboBox();
            this.load_button = new System.Windows.Forms.Button();
            this.stories_comboBox = new System.Windows.Forms.ComboBox();
            this.category_label = new System.Windows.Forms.Label();
            this.story_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // categories_comboBox
            // 
            this.categories_comboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.categories_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categories_comboBox.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.categories_comboBox.FormattingEnabled = true;
            this.categories_comboBox.Location = new System.Drawing.Point(112, 65);
            this.categories_comboBox.Name = "categories_comboBox";
            this.categories_comboBox.Size = new System.Drawing.Size(317, 30);
            this.categories_comboBox.TabIndex = 1;
            this.categories_comboBox.TextChanged += new System.EventHandler(this.categories_comboBox_TextChanged);
            // 
            // load_button
            // 
            this.load_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.load_button.Font = new System.Drawing.Font("Castellar", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.load_button.Image = ((System.Drawing.Image)(resources.GetObject("load_button.Image")));
            this.load_button.Location = new System.Drawing.Point(198, 227);
            this.load_button.Margin = new System.Windows.Forms.Padding(2);
            this.load_button.Name = "load_button";
            this.load_button.Size = new System.Drawing.Size(145, 42);
            this.load_button.TabIndex = 5;
            this.load_button.Text = "LOAD";
            this.load_button.UseVisualStyleBackColor = true;
            this.load_button.Click += new System.EventHandler(this.load_button_Click);
            // 
            // stories_comboBox
            // 
            this.stories_comboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.stories_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.stories_comboBox.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.stories_comboBox.FormattingEnabled = true;
            this.stories_comboBox.Location = new System.Drawing.Point(112, 144);
            this.stories_comboBox.Name = "stories_comboBox";
            this.stories_comboBox.Size = new System.Drawing.Size(317, 30);
            this.stories_comboBox.TabIndex = 6;
            // 
            // category_label
            // 
            this.category_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.category_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_label.Location = new System.Drawing.Point(226, 32);
            this.category_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.category_label.Name = "category_label";
            this.category_label.Size = new System.Drawing.Size(90, 30);
            this.category_label.TabIndex = 12;
            this.category_label.Text = "Category:";
            this.category_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // story_label
            // 
            this.story_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.story_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.story_label.Location = new System.Drawing.Point(241, 112);
            this.story_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.story_label.Name = "story_label";
            this.story_label.Size = new System.Drawing.Size(59, 30);
            this.story_label.TabIndex = 13;
            this.story_label.Text = "Story:";
            this.story_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CategoryLoad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Crimson;
            this.ClientSize = new System.Drawing.Size(546, 337);
            this.Controls.Add(this.story_label);
            this.Controls.Add(this.category_label);
            this.Controls.Add(this.stories_comboBox);
            this.Controls.Add(this.load_button);
            this.Controls.Add(this.categories_comboBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CategoryLoad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Φόρτωση Ιστορίας";
            this.Load += new System.EventHandler(this.CategoryLoad_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox categories_comboBox;
        private System.Windows.Forms.Button load_button;
        private System.Windows.Forms.ComboBox stories_comboBox;
        private System.Windows.Forms.Label category_label;
        private System.Windows.Forms.Label story_label;
    }
}