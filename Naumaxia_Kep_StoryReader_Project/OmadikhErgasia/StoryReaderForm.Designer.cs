namespace OmadikhErgasia
{
    partial class StoryReaderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StoryReaderForm));
            this.read_button = new System.Windows.Forms.Button();
            this.resume_button = new System.Windows.Forms.Button();
            this.pause_button = new System.Windows.Forms.Button();
            this.volume_trackBar = new System.Windows.Forms.TrackBar();
            this.volume_label = new System.Windows.Forms.Label();
            this.story_richTextBox = new System.Windows.Forms.RichTextBox();
            this.randomStory_button = new System.Windows.Forms.Button();
            this.title_label = new System.Windows.Forms.Label();
            this.titleSpace_label = new System.Windows.Forms.Label();
            this.author_label = new System.Windows.Forms.Label();
            this.authorSpace_label = new System.Windows.Forms.Label();
            this.saveStory_button = new System.Windows.Forms.Button();
            this.idSpace_label = new System.Windows.Forms.Label();
            this.id_label = new System.Windows.Forms.Label();
            this.clearDatabase_button = new System.Windows.Forms.Button();
            this.loadStory_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.volume_trackBar)).BeginInit();
            this.SuspendLayout();
            // 
            // read_button
            // 
            this.read_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.read_button.Font = new System.Drawing.Font("Agency FB", 18F, System.Drawing.FontStyle.Bold);
            this.read_button.Image = ((System.Drawing.Image)(resources.GetObject("read_button.Image")));
            this.read_button.Location = new System.Drawing.Point(330, 264);
            this.read_button.Margin = new System.Windows.Forms.Padding(2);
            this.read_button.Name = "read_button";
            this.read_button.Size = new System.Drawing.Size(177, 61);
            this.read_button.TabIndex = 2;
            this.read_button.Text = "READ STORY";
            this.read_button.UseVisualStyleBackColor = true;
            this.read_button.Click += new System.EventHandler(this.read_button_Click);
            // 
            // resume_button
            // 
            this.resume_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.resume_button.Font = new System.Drawing.Font("Agency FB", 18F, System.Drawing.FontStyle.Bold);
            this.resume_button.Image = ((System.Drawing.Image)(resources.GetObject("resume_button.Image")));
            this.resume_button.Location = new System.Drawing.Point(550, 213);
            this.resume_button.Margin = new System.Windows.Forms.Padding(2);
            this.resume_button.Name = "resume_button";
            this.resume_button.Size = new System.Drawing.Size(126, 47);
            this.resume_button.TabIndex = 3;
            this.resume_button.Text = "RESUME";
            this.resume_button.UseVisualStyleBackColor = true;
            this.resume_button.Click += new System.EventHandler(this.resume_button_Click);
            // 
            // pause_button
            // 
            this.pause_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pause_button.Font = new System.Drawing.Font("Agency FB", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pause_button.Image = ((System.Drawing.Image)(resources.GetObject("pause_button.Image")));
            this.pause_button.Location = new System.Drawing.Point(160, 213);
            this.pause_button.Margin = new System.Windows.Forms.Padding(2);
            this.pause_button.Name = "pause_button";
            this.pause_button.Size = new System.Drawing.Size(126, 47);
            this.pause_button.TabIndex = 4;
            this.pause_button.Text = "PAUSE";
            this.pause_button.UseVisualStyleBackColor = true;
            this.pause_button.Click += new System.EventHandler(this.pause_button_Click);
            // 
            // volume_trackBar
            // 
            this.volume_trackBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.volume_trackBar.Location = new System.Drawing.Point(201, 365);
            this.volume_trackBar.Margin = new System.Windows.Forms.Padding(2);
            this.volume_trackBar.Maximum = 100;
            this.volume_trackBar.Name = "volume_trackBar";
            this.volume_trackBar.Size = new System.Drawing.Size(435, 45);
            this.volume_trackBar.TabIndex = 5;
            this.volume_trackBar.Value = 100;
            this.volume_trackBar.Scroll += new System.EventHandler(this.volume_trackBar_Scroll);
            // 
            // volume_label
            // 
            this.volume_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.volume_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.volume_label.Location = new System.Drawing.Point(379, 345);
            this.volume_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.volume_label.Name = "volume_label";
            this.volume_label.Size = new System.Drawing.Size(78, 26);
            this.volume_label.TabIndex = 6;
            this.volume_label.Text = "Volume:";
            // 
            // story_richTextBox
            // 
            this.story_richTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.story_richTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.story_richTextBox.Font = new System.Drawing.Font("Agency FB", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.story_richTextBox.Location = new System.Drawing.Point(290, 89);
            this.story_richTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.story_richTextBox.Name = "story_richTextBox";
            this.story_richTextBox.ReadOnly = true;
            this.story_richTextBox.Size = new System.Drawing.Size(256, 171);
            this.story_richTextBox.TabIndex = 7;
            this.story_richTextBox.Text = "";
            // 
            // randomStory_button
            // 
            this.randomStory_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.randomStory_button.Font = new System.Drawing.Font("Castellar", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.randomStory_button.Image = ((System.Drawing.Image)(resources.GetObject("randomStory_button.Image")));
            this.randomStory_button.Location = new System.Drawing.Point(290, 25);
            this.randomStory_button.Margin = new System.Windows.Forms.Padding(2);
            this.randomStory_button.Name = "randomStory_button";
            this.randomStory_button.Size = new System.Drawing.Size(126, 60);
            this.randomStory_button.TabIndex = 8;
            this.randomStory_button.Text = "Take random story";
            this.randomStory_button.UseVisualStyleBackColor = true;
            this.randomStory_button.Click += new System.EventHandler(this.randomStory_button_Click);
            // 
            // title_label
            // 
            this.title_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.title_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title_label.Location = new System.Drawing.Point(105, 41);
            this.title_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.title_label.Name = "title_label";
            this.title_label.Size = new System.Drawing.Size(75, 25);
            this.title_label.TabIndex = 9;
            this.title_label.Text = "Title:";
            this.title_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // titleSpace_label
            // 
            this.titleSpace_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.titleSpace_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleSpace_label.Location = new System.Drawing.Point(84, 66);
            this.titleSpace_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleSpace_label.Name = "titleSpace_label";
            this.titleSpace_label.Size = new System.Drawing.Size(118, 74);
            this.titleSpace_label.TabIndex = 10;
            this.titleSpace_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // author_label
            // 
            this.author_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.author_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.author_label.Location = new System.Drawing.Point(652, 41);
            this.author_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.author_label.Name = "author_label";
            this.author_label.Size = new System.Drawing.Size(75, 25);
            this.author_label.TabIndex = 11;
            this.author_label.Text = "Author:";
            this.author_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // authorSpace_label
            // 
            this.authorSpace_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.authorSpace_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.authorSpace_label.Location = new System.Drawing.Point(621, 66);
            this.authorSpace_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.authorSpace_label.Name = "authorSpace_label";
            this.authorSpace_label.Size = new System.Drawing.Size(129, 50);
            this.authorSpace_label.TabIndex = 12;
            this.authorSpace_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // saveStory_button
            // 
            this.saveStory_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.saveStory_button.Font = new System.Drawing.Font("Castellar", 11.25F, System.Drawing.FontStyle.Bold);
            this.saveStory_button.Image = ((System.Drawing.Image)(resources.GetObject("saveStory_button.Image")));
            this.saveStory_button.Location = new System.Drawing.Point(200, 265);
            this.saveStory_button.Margin = new System.Windows.Forms.Padding(2);
            this.saveStory_button.Name = "saveStory_button";
            this.saveStory_button.Size = new System.Drawing.Size(126, 60);
            this.saveStory_button.TabIndex = 13;
            this.saveStory_button.Text = "Save \r\nStory";
            this.saveStory_button.UseVisualStyleBackColor = true;
            this.saveStory_button.Click += new System.EventHandler(this.saveStory_button_Click);
            // 
            // idSpace_label
            // 
            this.idSpace_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.idSpace_label.Font = new System.Drawing.Font("Monotype Corsiva", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idSpace_label.Location = new System.Drawing.Point(364, 421);
            this.idSpace_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.idSpace_label.Name = "idSpace_label";
            this.idSpace_label.Size = new System.Drawing.Size(164, 25);
            this.idSpace_label.TabIndex = 14;
            this.idSpace_label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // id_label
            // 
            this.id_label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.id_label.Font = new System.Drawing.Font("Monotype Corsiva", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id_label.Location = new System.Drawing.Point(326, 422);
            this.id_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.id_label.Name = "id_label";
            this.id_label.Size = new System.Drawing.Size(39, 24);
            this.id_label.TabIndex = 15;
            this.id_label.Text = "ID:";
            this.id_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clearDatabase_button
            // 
            this.clearDatabase_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.clearDatabase_button.Font = new System.Drawing.Font("Castellar", 11.25F, System.Drawing.FontStyle.Bold);
            this.clearDatabase_button.Image = ((System.Drawing.Image)(resources.GetObject("clearDatabase_button.Image")));
            this.clearDatabase_button.Location = new System.Drawing.Point(511, 264);
            this.clearDatabase_button.Margin = new System.Windows.Forms.Padding(2);
            this.clearDatabase_button.Name = "clearDatabase_button";
            this.clearDatabase_button.Size = new System.Drawing.Size(126, 60);
            this.clearDatabase_button.TabIndex = 16;
            this.clearDatabase_button.Text = "Clear Database";
            this.clearDatabase_button.UseVisualStyleBackColor = true;
            this.clearDatabase_button.Click += new System.EventHandler(this.clearDatabase_button_Click);
            // 
            // loadStory_button
            // 
            this.loadStory_button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadStory_button.Font = new System.Drawing.Font("Castellar", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadStory_button.Image = ((System.Drawing.Image)(resources.GetObject("loadStory_button.Image")));
            this.loadStory_button.Location = new System.Drawing.Point(420, 25);
            this.loadStory_button.Margin = new System.Windows.Forms.Padding(2);
            this.loadStory_button.Name = "loadStory_button";
            this.loadStory_button.Size = new System.Drawing.Size(126, 60);
            this.loadStory_button.TabIndex = 17;
            this.loadStory_button.Text = "Load Story";
            this.loadStory_button.UseVisualStyleBackColor = true;
            this.loadStory_button.Click += new System.EventHandler(this.loadStory_button_Click);
            // 
            // StoryReaderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Crimson;
            this.ClientSize = new System.Drawing.Size(820, 461);
            this.Controls.Add(this.loadStory_button);
            this.Controls.Add(this.clearDatabase_button);
            this.Controls.Add(this.id_label);
            this.Controls.Add(this.idSpace_label);
            this.Controls.Add(this.saveStory_button);
            this.Controls.Add(this.authorSpace_label);
            this.Controls.Add(this.author_label);
            this.Controls.Add(this.titleSpace_label);
            this.Controls.Add(this.title_label);
            this.Controls.Add(this.randomStory_button);
            this.Controls.Add(this.story_richTextBox);
            this.Controls.Add(this.volume_label);
            this.Controls.Add(this.volume_trackBar);
            this.Controls.Add(this.pause_button);
            this.Controls.Add(this.resume_button);
            this.Controls.Add(this.read_button);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "StoryReaderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Story Reader";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StoryReaderForm_FormClosing);
            this.Load += new System.EventHandler(this.StoryReaderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.volume_trackBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button read_button;
        private System.Windows.Forms.Button resume_button;
        private System.Windows.Forms.Button pause_button;
        private System.Windows.Forms.TrackBar volume_trackBar;
        private System.Windows.Forms.Label volume_label;
        private System.Windows.Forms.RichTextBox story_richTextBox;
        private System.Windows.Forms.Button randomStory_button;
        private System.Windows.Forms.Label title_label;
        private System.Windows.Forms.Label titleSpace_label;
        private System.Windows.Forms.Label author_label;
        private System.Windows.Forms.Label authorSpace_label;
        private System.Windows.Forms.Button saveStory_button;
        private System.Windows.Forms.Label idSpace_label;
        private System.Windows.Forms.Label id_label;
        private System.Windows.Forms.Button clearDatabase_button;
        private System.Windows.Forms.Button loadStory_button;
    }
}

