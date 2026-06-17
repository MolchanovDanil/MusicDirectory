using System;
using System.Collections.Generic;

namespace MusicDirectory
{
    /// <summary>
    /// Клас, що описує музичний диск (альбом).
    /// </summary>
    public class Disk
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public List<string> SongIds { get; set; } = new List<string>(); // Перелік посилань на пісні
    }
}