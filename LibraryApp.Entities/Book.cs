namespace LibraryApp.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int PublishYear { get; set; }
        public int PageCount { get; set; }
        public bool IsAvailable { get; set; }
    }
}