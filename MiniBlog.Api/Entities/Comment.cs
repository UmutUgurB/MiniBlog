namespace MiniBlog.Api.Entities
{
    public class Comment
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Text { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int BlogId { get; set; } 
        public Blog Blog { get; set; }  
    }
}
