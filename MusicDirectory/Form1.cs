namespace MusicDirectory
{
    public partial class Form1 : Form
    {
        MusicManager manager = new MusicManager();
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string title = txtSongTitle.Text.Trim();

            // Перевірка 1: чи ввели назву
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Будь ласка, введіть назву пісні!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Перевірка 2: чи вибрали гурт у першому списку
            if (lstArtists.SelectedIndex == -1)
            {
                MessageBox.Show("Будь ласка, виберіть гурт зі списку зліва!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Знаходимо вибраного виконавця (за індексом)
            Artist selectedArtist = manager.Artists[lstArtists.SelectedIndex];

            // Створюємо пісню і прив'язуємо до виконавця
            Song newSong = new Song { Title = title, ArtistId = selectedArtist.Id };
            manager.Songs.Add(newSong);

            // Додаємо на екран
            lstSongs.Items.Add(newSong.Title);
            txtSongTitle.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            string name = txtArtistName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Будь ласка, введіть назву гурту!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Artist newArtist = new Artist { Name = name };
            manager.Artists.Add(newArtist);
            lstArtists.Items.Add(newArtist.Name);
            txtArtistName.Clear();
        }

        private void btnAddArtist_Click(object sender, EventArgs e)
        {
            string name = txtArtistName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Будь ласка, введіть назву гурту!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Artist newArtist = new Artist { Name = name };
            manager.Artists.Add(newArtist);
            lstArtists.Items.Add(newArtist.Name);
            txtArtistName.Clear();
        }

        private void btnAddDisk_Click(object sender, EventArgs e)
        {
            string title = txtDiskTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Будь ласка, введіть назву диску!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Disk newDisk = new Disk { Title = title };

            // Якщо користувач виділив пісню у другому списку, одразу додаємо її на диск
            if (lstSongs.SelectedIndex != -1)
            {
                Song selectedSong = manager.Songs[lstSongs.SelectedIndex];
                newDisk.SongIds.Add(selectedSong.Id);
            }

            manager.Disks.Add(newDisk);
            lstDisks.Items.Add(newDisk.Title);
            txtDiskTitle.Clear();
        }

        private void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                manager.SaveData("music_data.json");
                MessageBox.Show("Дані успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилкка при збереженні: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                // Завантажуємо дані з файлу в наш менеджер
                manager = MusicManager.LoadData("music_data.json");

                // Очищаємо старі дані з екрану
                lstArtists.Items.Clear();
                lstSongs.Items.Clear();
                lstDisks.Items.Clear();

                // Заповнюємо списки заново тим, що прочитали з файлу
                foreach (var artist in manager.Artists)
                {
                    lstArtists.Items.Add(artist.Name);
                }
                foreach (var song in manager.Songs)
                {
                    lstSongs.Items.Add(song.Title);
                }
                foreach (var disk in manager.Disks)
                {
                    lstDisks.Items.Add(disk.Title);
                }

                MessageBox.Show("Дані успішно завантажено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при завантаженні: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchSongs_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть назву гурту для пошуку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Шукаємо пісні через наш менеджер
            var foundSongs = manager.GetSongsByArtist(query);

            // Очищаємо список результатів перед новим виводом
            lstSearchResults.Items.Clear();

            if (foundSongs.Count == 0)
            {
                lstSearchResults.Items.Add("Нічого не знайдено.");
            }
            else
            {
                foreach (var song in foundSongs)
                {
                    lstSearchResults.Items.Add(song.Title);
                }
            }
        }

        private void btnSearchDisks_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введіть назву пісні для пошуку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Шукаємо диски через менеджер
            var foundDisks = manager.GetDisksBySong(query);

            // Очищаємо список
            lstSearchResults.Items.Clear();

            if (foundDisks.Count == 0)
            {
                lstSearchResults.Items.Add("Нічого не знайдено.");
            }
            else
            {
                foreach (var disk in foundDisks)
                {
                    lstSearchResults.Items.Add(disk.Title);
                }
            }
        }
    }
}
