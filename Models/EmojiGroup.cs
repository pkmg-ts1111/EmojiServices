using System.Collections.Generic;

namespace EmojiServices.Models
{
    public class EmojiGroup
    {
        public string Subgroup { get; set; } = "";
        public List<EmojiItem> Items { get; set; } = new();
    }
}