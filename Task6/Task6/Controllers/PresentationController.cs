using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task6.AppDbContext;
using Task6.Models;

namespace Task6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PresentationController : ControllerBase
    {
        private readonly Context _context;

        public PresentationController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Presentation>>> Get()
        {
            try
            {
                var presentations = await _context.Presentations
                    .Include(p => p.Slides.OrderBy(s => s.Order))
                    .Include(p => p.ConnectedUsers)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(presentations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<List<Presentation>> GetById(int id)
        {
            try
            {
                var presentation = _context.Presentations
                    .Include(p => p.Slides.OrderBy(s => s.Order))
                    .Include(p => p.ConnectedUsers)
                    .FirstOrDefault(p => p.Id == id);

                if (presentation == null)
                {
                    return NotFound();
                }

                return Ok(presentation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Presentation>> Post([FromBody]Presentation presentation)
        {
            try
            {

                _context.Presentations.Add(presentation);
                await _context.SaveChangesAsync();

                var initialSlide = new Slide
                {
                    PresentationId = presentation.Id,
                    Order = 0,
                    Content = "{}",
                    LastModified = DateTime.UtcNow
                };

                _context.Slides.Add(initialSlide);
                await _context.SaveChangesAsync();

                var createdPresentation = await _context.Presentations
                    .Include(p => p.Slides)
                    .FirstAsync(p => p.Id == presentation.Id);

                return CreatedAtAction(nameof(Get), new { id = presentation.Id }, presentation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var presentation = await _context.Presentations.FindAsync(id);
                if (presentation == null)
                {
                    return NotFound();
                }

                _context.Presentations.Remove(presentation);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }


    }
}
