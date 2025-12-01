using System.Text.Json;

namespace MiniBlog.Api.Entities
{
    public class Blog
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  
        public DateTime? UpdatedAt { get; set; }    
        public int CategoryId { get; set; }
        public BlogCategory BlogCategory { get; set; }
        public ICollection<Comment> Comments { get; set; }  = new List<Comment>();  

    }
}
