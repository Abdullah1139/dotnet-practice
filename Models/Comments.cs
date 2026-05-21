using System;

namespace MyApi.Models // Make sure this matches your project's namespace structure
{
    public class Comment
    {
        public int Id { get; set; }
        public string Title { get; set; }=string.Empty;
        public string Author { get; set; }=string.Empty;
        public string Content { get; set; }=string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // If this belongs to a specific Post, you've likely got a Foreign Key:
        public int? StockId { get; set; }
        public Stock? Stock { get; set; }
    }
}