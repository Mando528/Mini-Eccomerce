using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.AttachmentsDtos;
using Mini_Eccomerce.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Webp;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentsController : ControllerBase
    {
        public EccomerceDbContext _context;
        
        public AttachmentsController(EccomerceDbContext context)
        {
            _context = context;
        }


        [HttpPost("Create-Attachment")]
        [Authorize]

        public async Task<ActionResult<CreateAttachmentResponse>> CreateAttachment([FromForm] CreateAttachmentRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("No file uploaded.");

            // 1. Allowed MIME types
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(request.File.ContentType))
                return BadRequest("Only image files are allowed (jpg, png, gif, webp).");

            // 2. Allowed extensions
            var ext = Path.GetExtension(request.File.FileName).ToLower();
            var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (!allowedExt.Contains(ext))
                return BadRequest("Invalid image file extension.");

            // 3. Validate actual image content (prevents fake files)
            try
            {
                using var img = SixLabors.ImageSharp.Image.Load(request.File.OpenReadStream());
            }
            catch
            {
                return BadRequest("Uploaded file is not a valid image.");
            }

            // 4. Copy to memory
            using var ms = new MemoryStream();
            await request.File.CopyToAsync(ms);

            var attachment = new ImageModel
            {
                FileName = request.File.FileName,
                ContentType = request.File.ContentType,
                ImageData = ms.ToArray(),
            };

            await _context.Images.AddAsync(attachment);
            await _context.SaveChangesAsync();

            var response = new CreateAttachmentResponse
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                UploadedAt = attachment.UploadedAt
            };

            return Ok(response);
        }



        [HttpGet("Open-Attachment-By-Id/{id}")]
        [Authorize]

        public async Task<IActionResult> OpenAttachmentById(Guid id) { 
            var attachment = await _context.Images.FindAsync(id);
            if(attachment == null)
            {
                return NotFound("Attachment not found.");
            }

            return File(attachment.ImageData, attachment.ContentType, attachment.FileName);
        }

    }
}
