using KitapProjesi.API.Data;
using KitapProjesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitapProjesi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PhotosController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo == null)
            {
                return NotFound();
            }

            return File(photo.Data, photo.ContentType);
        }

        
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookPhoto(int bookId)
        {
            var photo = await _context.Photos
                .FirstOrDefaultAsync(p => p.BookId == bookId);

            if (photo == null)
            {
                return NotFound();
            }

            return File(photo.Data, photo.ContentType);
        }

        
        [HttpPost]
        public async Task<IActionResult> UploadPhoto(IFormFile file, int bookId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            
            if (!file.ContentType.StartsWith("image/"))
            {
                return BadRequest("File must be an image");
            }

            
            if (file.Length > 5 * 1024 * 1024)
            {
                return BadRequest("File size must be less than 5MB");
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            var photo = new Photo
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Data = memoryStream.ToArray(),
                BookId = bookId,
                UploadDate = DateTime.UtcNow
            };

            
            var existingPhoto = await _context.Photos.FirstOrDefaultAsync(p => p.BookId == bookId);
            if (existingPhoto != null)
            {
                _context.Photos.Remove(existingPhoto);
            }

            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();

            return Ok(new { id = photo.Id, message = "Photo uploaded successfully" });
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo == null)
            {
                return NotFound();
            }

            _context.Photos.Remove(photo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Photo deleted successfully" });
        }
    }
} 