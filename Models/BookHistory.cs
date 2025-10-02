namespace LibraryMvc.Models
{
    public class BookHistory
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Changes { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
