namespace MusicDirectory
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstArtists = new ListBox();
            lstSongs = new ListBox();
            lstDisks = new ListBox();
            txtArtistName = new TextBox();
            txtSongTitle = new TextBox();
            txtDiskTitle = new TextBox();
            btnAddArtist = new Button();
            btnAddSong = new Button();
            btnAddDisk = new Button();
            btnSaveData = new Button();
            btnLoadData = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // lstArtists
            // 
            lstArtists.FormattingEnabled = true;
            lstArtists.Location = new Point(38, 56);
            lstArtists.Name = "lstArtists";
            lstArtists.Size = new Size(240, 164);
            lstArtists.TabIndex = 0;
            // 
            // lstSongs
            // 
            lstSongs.FormattingEnabled = true;
            lstSongs.Location = new Point(335, 56);
            lstSongs.Name = "lstSongs";
            lstSongs.Size = new Size(240, 164);
            lstSongs.TabIndex = 1;
            // 
            // lstDisks
            // 
            lstDisks.FormattingEnabled = true;
            lstDisks.Location = new Point(634, 56);
            lstDisks.Name = "lstDisks";
            lstDisks.Size = new Size(240, 164);
            lstDisks.TabIndex = 2;
            // 
            // txtArtistName
            // 
            txtArtistName.Location = new Point(38, 239);
            txtArtistName.Name = "txtArtistName";
            txtArtistName.Size = new Size(240, 39);
            txtArtistName.TabIndex = 3;
            // 
            // txtSongTitle
            // 
            txtSongTitle.Location = new Point(334, 239);
            txtSongTitle.Name = "txtSongTitle";
            txtSongTitle.Size = new Size(241, 39);
            txtSongTitle.TabIndex = 4;
            // 
            // txtDiskTitle
            // 
            txtDiskTitle.Location = new Point(634, 239);
            txtDiskTitle.Name = "txtDiskTitle";
            txtDiskTitle.Size = new Size(240, 39);
            txtDiskTitle.TabIndex = 5;
            // 
            // btnAddArtist
            // 
            btnAddArtist.Location = new Point(38, 298);
            btnAddArtist.Name = "btnAddArtist";
            btnAddArtist.Size = new Size(240, 46);
            btnAddArtist.TabIndex = 6;
            btnAddArtist.Text = "Додати гурт";
            btnAddArtist.UseVisualStyleBackColor = true;
            // 
            // btnAddSong
            // 
            btnAddSong.Location = new Point(335, 298);
            btnAddSong.Name = "btnAddSong";
            btnAddSong.Size = new Size(240, 46);
            btnAddSong.TabIndex = 7;
            btnAddSong.Text = "Додати пісню";
            btnAddSong.UseVisualStyleBackColor = true;
            btnAddSong.Click += button2_Click;
            // 
            // btnAddDisk
            // 
            btnAddDisk.Location = new Point(634, 298);
            btnAddDisk.Name = "btnAddDisk";
            btnAddDisk.Size = new Size(240, 46);
            btnAddDisk.TabIndex = 8;
            btnAddDisk.Text = "Додати диск";
            btnAddDisk.UseVisualStyleBackColor = true;
            // 
            // btnSaveData
            // 
            btnSaveData.Location = new Point(640, 568);
            btnSaveData.Name = "btnSaveData";
            btnSaveData.Size = new Size(234, 86);
            btnSaveData.TabIndex = 9;
            btnSaveData.Text = "Зберегти дані";
            btnSaveData.UseVisualStyleBackColor = true;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(38, 568);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(234, 86);
            btnLoadData.TabIndex = 10;
            btnLoadData.Text = "Завантажити дані";
            btnLoadData.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 9);
            label1.Name = "label1";
            label1.Size = new Size(165, 32);
            label1.TabIndex = 11;
            label1.Text = "Список гуртів";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(363, 9);
            label2.Name = "label2";
            label2.Size = new Size(171, 32);
            label2.TabIndex = 12;
            label2.Text = "Список пісень";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(664, 9);
            label3.Name = "label3";
            label3.Size = new Size(170, 32);
            label3.TabIndex = 13;
            label3.Text = "Список дисків";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 674);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnLoadData);
            Controls.Add(btnSaveData);
            Controls.Add(btnAddDisk);
            Controls.Add(btnAddSong);
            Controls.Add(btnAddArtist);
            Controls.Add(txtDiskTitle);
            Controls.Add(txtSongTitle);
            Controls.Add(txtArtistName);
            Controls.Add(lstDisks);
            Controls.Add(lstSongs);
            Controls.Add(lstArtists);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstArtists;
        private ListBox lstSongs;
        private ListBox lstDisks;
        private TextBox txtArtistName;
        private TextBox txtSongTitle;
        private TextBox txtDiskTitle;
        private Button btnAddArtist;
        private Button btnAddSong;
        private Button btnAddDisk;
        private Button btnSaveData;
        private Button btnLoadData;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
