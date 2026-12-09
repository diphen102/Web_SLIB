using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.Models.DTOs
{
    public class BookAuthorDTO : BookAuthor
    {
        public string AuthorName { get; set; } = string.Empty;
    }

    public class BookCategoryDTO : BookCategory
    {
        public string CategoryName { get; set; } = string.Empty;
    }

    public class BookCopyDTO : BookCopy
    {
        public string LocationName { get; set; } = string.Empty;
        public string LocationCode { get; set; } = string.Empty;
    }
}