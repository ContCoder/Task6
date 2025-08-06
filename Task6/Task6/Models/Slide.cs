namespace Task6.Models
{
    public class Slide
    {
        public int Id { get; set; }
        public int PresentationId { get; set; }
        public int Order { get; set; }
        public string Content { get; set; } = "{}";
        public DateTime LastModified { get; set; }

        public virtual Presentation Presentation { get; set; } = null!;
    }
}
