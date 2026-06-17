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
            btnSearchSongs = new Button();
            btnSearchDisks = new Button();
            txtSearch = new TextBox();
            lstSearchResults = new ListBox();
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
            btnAddArtist.Click += btnAddArtist_Click;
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
            btnAddDisk.Click += btnAddDisk_Click;
            // 
            // btnSaveData
            // 
            btnSaveData.Location = new Point(668, 910);
            btnSaveData.Name = "btnSaveData";
            btnSaveData.Size = new Size(234, 86);
            btnSaveData.TabIndex = 9;
            btnSaveData.Text = "Зберегти дані";
            btnSaveData.UseVisualStyleBackColor = true;
            btnSaveData.Click += btnSaveData_Click;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(12, 910);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(234, 86);
            btnLoadData.TabIndex = 10;
            btnLoadData.Text = "Завантажити дані";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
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
            // btnSearchSongs
            // 
            btnSearchSongs.Location = new Point(335, 413);
            btnSearchSongs.Name = "btnSearchSongs";
            btnSearchSongs.Size = new Size(228, 39);
            btnSearchSongs.TabIndex = 14;
            btnSearchSongs.Text = "Знайти пісні гурту";
            btnSearchSongs.UseVisualStyleBackColor = true;
            btnSearchSongs.Click += btnSearchSongs_Click;
            // 
            // btnSearchDisks
            // 
            btnSearchDisks.Location = new Point(616, 413);
            btnSearchDisks.Name = "btnSearchDisks";
            btnSearchDisks.Size = new Size(286, 39);
            btnSearchDisks.TabIndex = 15;
            btnSearchDisks.Text = "Знайти диски з піснею";
            btnSearchDisks.UseVisualStyleBackColor = true;
            btnSearchDisks.Click += btnSearchDisks_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(38, 413);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(270, 39);
            txtSearch.TabIndex = 16;
            // 
            // lstSearchResults
            // 
            lstSearchResults.FormattingEnabled = true;
            lstSearchResults.Location = new Point(38, 483);
            lstSearchResults.Name = "lstSearchResults";
            lstSearchResults.Size = new Size(864, 228);
            lstSearchResults.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 1008);
            Controls.Add(lstSearchResults);
            Controls.Add(txtSearch);
            Controls.Add(btnSearchDisks);
            Controls.Add(btnSearchSongs);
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
        private Button btnSearchSongs;
        private Button btnSearchDisks;
        private TextBox txtSearch;
        private ListBox lstSearchResults;
    }
}
