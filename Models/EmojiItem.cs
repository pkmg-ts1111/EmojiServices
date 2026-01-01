namespace EmojiServices.Models
{
    public class EmojiItem
    {
        public string CodePoint { get; set; } = "";
        public string Status { get; set; } = "";
        public string EmojiChar { get; set; } = "";
        public string Name { get; set; } = "";
        public string ArtistAlbum => $"{EmojiChar} - {Name}";
    }
}