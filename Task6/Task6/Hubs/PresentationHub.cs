using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Task6.AppDbContext;
using Task6.Models;
using static Task6.Models.User;

namespace Task6.Hubs
{
    public class PresentationHub : Hub
    {
        private readonly Context _context;

        public PresentationHub(Context context)
        {
            _context = context;
        }

        public async Task JoinPresentation(int presentationId, string name)
        {
            try
            {
                var presentation = await _context.Presentations.FindAsync(presentationId);
                if (presentation == null)
                {
                    await Clients.Caller.SendAsync("Error", "Presentation not found");
                    return;
                }

                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.ConnectionId == Context.ConnectionId);

                if (existingUser is null)
                {
                    var user = new User
                    {
                        Name = name,
                        ConnectionId = Context.ConnectionId,
                        PresentationId = presentationId,
                        Role = UserRole.Editor,
                        JoinedAt = DateTime.UtcNow
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                await Groups.AddToGroupAsync(Context.ConnectionId, $"presentation_{presentationId}");

                var users = await _context.Users
                    .Where(u => u.PresentationId == presentationId)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        Role = u.Role.ToString(),
                        u.JoinedAt
                    })
                    .ToListAsync();

                await Clients.Group($"presentation_{presentationId}")
                    .SendAsync("NewUser", users);

                var presentationinfo = await _context.Presentations.Include(p => p.Slides.OrderBy(s => s.Order)).FirstAsync(p => p.Id == presentationId);

                await Clients.Caller.SendAsync("PresentationData", presentation);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to join presentation");
            }
        }

        public async Task UpdateSlide(int presentationId, int slideId, string slideContent)
        {
            try
            {
                var slide = await _context.Slides.FindAsync(slideId);
                if (slide != null)
                {
                    slide.Content = slideContent;
                    slide.LastModified = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    await Clients.OthersInGroup($"presentation_{presentationId}").SendAsync("SlideUpdated", slideId, slideContent);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to update slide");
            }
        }

        public async Task LeavePresentation(int presentation)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.ConnectionId == Context.ConnectionId);

                if (user != null)
                {
                    var presentationId = user.PresentationId;

                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();

                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"presentation_{presentationId}");

                    var users = await _context.Users.Where(u => u.PresentationId == presentationId).ToListAsync();

                    await Clients.Group($"presentation_{presentationId}")
                        .SendAsync("UsersUpdated", users);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Error leaving presentation");
            }

        }
    }
}
