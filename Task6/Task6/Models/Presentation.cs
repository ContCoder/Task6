namespace Task6.Models
{
    public class Presentation
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public int CreatorId { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;

        public virtual ICollection<Slide> Slides { get; set; }
        public virtual ICollection<User> ConnectedUsers { get; set; }
    }
}
