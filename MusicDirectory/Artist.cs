using System;

namespace MusicDirectory
{
    /// <summary>
    /// Клас, що описує музичного виконавця або гурт.
    /// </summary>
    public class Artist
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
    }
}