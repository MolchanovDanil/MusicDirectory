using System;

namespace MusicDirectory
{
    /// <summary>
    /// Клас, що описує пісню.
    /// </summary>
    public class Song
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string ArtistId { get; set; } // Посилання на виконавця
    }
}