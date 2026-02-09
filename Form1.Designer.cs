namespace AudioEditor
{
    partial class AudioEditor
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AudioEditor));
            this.volumeButton = new System.Windows.Forms.Button();
            this.playButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.recordButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.speedButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.effectsButton = new System.Windows.Forms.Button();
            this.pauseButton = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.uploadButton = new System.Windows.Forms.Button();
            this.downloadButton = new System.Windows.Forms.Button();
            this.recordingLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // volumeButton
            // 
            this.volumeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.volumeButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("volumeButton.BackgroundImage")));
            this.volumeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.volumeButton.FlatAppearance.BorderSize = 0;
            this.volumeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.volumeButton.Location = new System.Drawing.Point(22, 18);
            this.volumeButton.Name = "volumeButton";
            this.volumeButton.Size = new System.Drawing.Size(65, 65);
            this.volumeButton.TabIndex = 0;
            this.volumeButton.UseVisualStyleBackColor = false;
            this.volumeButton.Click += new System.EventHandler(this.volumeButton_Click);
            // 
            // playButton
            // 
            this.playButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.playButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("playButton.BackgroundImage")));
            this.playButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.playButton.FlatAppearance.BorderSize = 0;
            this.playButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playButton.Location = new System.Drawing.Point(116, 17);
            this.playButton.Name = "playButton";
            this.playButton.Size = new System.Drawing.Size(65, 65);
            this.playButton.TabIndex = 1;
            this.playButton.UseVisualStyleBackColor = false;
            this.playButton.Click += new System.EventHandler(this.playButton_Click_1);
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.stopButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("stopButton.BackgroundImage")));
            this.stopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.stopButton.FlatAppearance.BorderSize = 0;
            this.stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stopButton.Location = new System.Drawing.Point(215, 17);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(65, 65);
            this.stopButton.TabIndex = 2;
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // recordButton
            // 
            this.recordButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.recordButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("recordButton.BackgroundImage")));
            this.recordButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.recordButton.FlatAppearance.BorderSize = 0;
            this.recordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.recordButton.Location = new System.Drawing.Point(320, 18);
            this.recordButton.Name = "recordButton";
            this.recordButton.Size = new System.Drawing.Size(65, 65);
            this.recordButton.TabIndex = 3;
            this.recordButton.UseVisualStyleBackColor = false;
            this.recordButton.Click += new System.EventHandler(this.recordButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panel1.Controls.Add(this.speedButton);
            this.panel1.Controls.Add(this.editButton);
            this.panel1.Controls.Add(this.effectsButton);
            this.panel1.Controls.Add(this.volumeButton);
            this.panel1.Controls.Add(this.stopButton);
            this.panel1.Controls.Add(this.recordButton);
            this.panel1.Controls.Add(this.playButton);
            this.panel1.Controls.Add(this.pauseButton);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(756, 100);
            this.panel1.TabIndex = 4;
            // 
            // speedButton
            // 
            this.speedButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.speedButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("speedButton.BackgroundImage")));
            this.speedButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.speedButton.FlatAppearance.BorderSize = 0;
            this.speedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.speedButton.Location = new System.Drawing.Point(663, 17);
            this.speedButton.Name = "speedButton";
            this.speedButton.Size = new System.Drawing.Size(65, 65);
            this.speedButton.TabIndex = 8;
            this.speedButton.UseVisualStyleBackColor = false;
            this.speedButton.Click += new System.EventHandler(this.speedButton_Click);
            // 
            // editButton
            // 
            this.editButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.editButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("editButton.BackgroundImage")));
            this.editButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.editButton.FlatAppearance.BorderSize = 0;
            this.editButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editButton.Location = new System.Drawing.Point(430, 17);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(65, 65);
            this.editButton.TabIndex = 7;
            this.editButton.UseVisualStyleBackColor = false;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // effectsButton
            // 
            this.effectsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.effectsButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("effectsButton.BackgroundImage")));
            this.effectsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.effectsButton.FlatAppearance.BorderSize = 0;
            this.effectsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.effectsButton.Location = new System.Drawing.Point(544, 17);
            this.effectsButton.Name = "effectsButton";
            this.effectsButton.Size = new System.Drawing.Size(65, 65);
            this.effectsButton.TabIndex = 6;
            this.effectsButton.UseVisualStyleBackColor = false;
            this.effectsButton.Click += new System.EventHandler(this.effectsButton_Click);
            // 
            // pauseButton
            // 
            this.pauseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pauseButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pauseButton.BackgroundImage")));
            this.pauseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pauseButton.FlatAppearance.BorderSize = 0;
            this.pauseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pauseButton.Location = new System.Drawing.Point(116, 17);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Size = new System.Drawing.Size(65, 65);
            this.pauseButton.TabIndex = 9;
            this.pauseButton.UseVisualStyleBackColor = false;
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click_1);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panel3.Controls.Add(this.uploadButton);
            this.panel3.Controls.Add(this.downloadButton);
            this.panel3.Location = new System.Drawing.Point(1044, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(208, 100);
            this.panel3.TabIndex = 7;
            // 
            // uploadButton
            // 
            this.uploadButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.uploadButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("uploadButton.BackgroundImage")));
            this.uploadButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.uploadButton.FlatAppearance.BorderSize = 0;
            this.uploadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uploadButton.Location = new System.Drawing.Point(117, 18);
            this.uploadButton.Name = "uploadButton";
            this.uploadButton.Size = new System.Drawing.Size(65, 65);
            this.uploadButton.TabIndex = 10;
            this.uploadButton.UseVisualStyleBackColor = false;
            this.uploadButton.Click += new System.EventHandler(this.uploadButton_Click);
            // 
            // downloadButton
            // 
            this.downloadButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.downloadButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("downloadButton.BackgroundImage")));
            this.downloadButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.downloadButton.FlatAppearance.BorderSize = 0;
            this.downloadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.downloadButton.Location = new System.Drawing.Point(25, 18);
            this.downloadButton.Name = "downloadButton";
            this.downloadButton.Size = new System.Drawing.Size(65, 65);
            this.downloadButton.TabIndex = 9;
            this.downloadButton.UseVisualStyleBackColor = false;
            this.downloadButton.Click += new System.EventHandler(this.downloadButton_Click_1);
            // 
            // recordingLabel
            // 
            this.recordingLabel.AutoSize = true;
            this.recordingLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.recordingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.recordingLabel.ForeColor = System.Drawing.SystemColors.Control;
            this.recordingLabel.Location = new System.Drawing.Point(13, 595);
            this.recordingLabel.Name = "recordingLabel";
            this.recordingLabel.Size = new System.Drawing.Size(60, 24);
            this.recordingLabel.TabIndex = 8;
            this.recordingLabel.Text = "label1";
            this.recordingLabel.Visible = false;
            // 
            // AudioEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1264, 661);
            this.Controls.Add(this.recordingLabel);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "AudioEditor";
            this.Text = "AudioEditor";
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button volumeButton;
        private System.Windows.Forms.Button playButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button recordButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button effectsButton;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button speedButton;
        private System.Windows.Forms.Button uploadButton;
        private System.Windows.Forms.Button downloadButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Label recordingLabel;
    }
}

