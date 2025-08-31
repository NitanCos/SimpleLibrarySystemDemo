// LibrarySystem.Models/LibraryUser.cs
namespace LibrarySystem.Models
{
    public class LibraryUser
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string? Email { get; set; }
    }
}

// LibrarySystem.Models/Book.cs
namespace LibrarySystem.Models
{
    public class Book
    {
        public string ISBN { get; set; }
        public string BookName { get; set; }
        public int BookValue { get; set; }
    }
}

// LibrarySystem.Models/BorrowRecord.cs
namespace LibrarySystem.Models
{
    public class BorrowRecord
    {
        public string BorrowId { get; set; }
        public string BookISBN { get; set; }
        public string BorrowBookName { get; set; }
        public string UserId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}