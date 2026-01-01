using System.Collections.Generic;

namespace EmojiServices.Models
{
    public class AppConfig
    {
        public string AppName { get; set; } = "EmojiServices";
        public string EmojiVersion { get; set; } = "12.1";
        public int PngSize { get; set; } = 128;
        public bool SaveIcon { get; set; } = false;
        public List<EmojiItem> Favorites { get; set; } = new();
    }
}