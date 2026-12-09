using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.Models.DTOs
{
    public class BookDTO : Book
    {
        public string PublisherName { get; set; } = string.Empty;
        public string LanguageName { get; set; } = string.Empty;
        public string AuthorNames { get; set; } = string.Empty;
        public string CategoryNames { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }
}