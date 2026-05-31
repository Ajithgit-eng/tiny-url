namespace TinyUrl.Api.Models
{
    public class TinyUrlEntry
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public bool IsPrivate { get; set; } = false;
        public int Clicks { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}