
namespace Task6.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ConnectionId { get; set; }
        public int PresentationId { get; set; }
        public UserRole Role { get; set; } = UserRole.Viewer;
        public DateTime JoinedAt { get; set; }
        public virtual Presentation Presentation { get; set; } = null!;

        public enum UserRole
        {
            Creator = 0,
            Editor = 1,
            Viewer = 2
        }
    }
}
