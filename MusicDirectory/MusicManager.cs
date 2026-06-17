using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace MusicDirectory
{
    /// <summary>
    /// Головний менеджер для роботи з даними (додавання, пошук, збереження).
    /// </summary>
    public class MusicManager
    {
        public List<Artist> Artists { get; set; } = new List<Artist>();
        public List<Song> Songs { get; set; } = new List<Song>();
        public List<Disk> Disks { get; set; } = new List<Disk>();

        /// <summary>
        /// Пошук усіх пісень заданого гурту.
        /// </summary>
        public List<Song> GetSongsByArtist(string artistName)
        {
            var artist = Artists.FirstOrDefault(a => a.Name.Equals(artistName, StringComparison.OrdinalIgnoreCase));
            if (artist == null) return new List<Song>();

            return Songs.Where(s => s.ArtistId == artist.Id).ToList();
        }

        /// <summary>
        /// Пошук усіх дисків де зустрічається задана пісня.
        /// </summary>
        public List<Disk> GetDisksBySong(string songTitle)
        {
            var song = Songs.FirstOrDefault(s => s.Title.Equals(songTitle, StringComparison.OrdinalIgnoreCase));
            if (song == null) return new List<Disk>();

            return Disks.Where(d => d.SongIds.Contains(song.Id)).ToList();
        }

        /// <summary>
        /// Збереження даних у JSON файл.
        /// </summary>
        public void SaveData(string filePath)
        {
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Завантаження даних з JSON файлу.
        /// </summary>
        public static MusicManager LoadData(string filePath)
        {
            if (!File.Exists(filePath)) return new MusicManager();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<MusicManager>(json) ?? new MusicManager();
        }
    }
}