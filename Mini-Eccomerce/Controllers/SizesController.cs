using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.SizesDtos;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SizesController : ControllerBase
    {
        public readonly EccomerceDbContext _context;

        public SizesController(EccomerceDbContext context)
        {
            _context = context;
        }


        [HttpPost("Create-Size")]
        [Authorize]

        public async Task<ActionResult<CreateSizeResponse>> CreateSize([FromBody] CreateSizeRequest request)
        {
            if (string.IsNullOrEmpty(request.name))
            {
                return BadRequest("Name can't be empty");
            }

            var size = new Size
            {
                name = request.name
            };

            await _context.Sizes.AddAsync(size);
            await _context.SaveChangesAsync();


            var response = new CreateSizeResponse
            {
                id = size.sizeId,
                name = size.name
            };

            return Ok(response);


        }

        [HttpPost("Get-All-Sizes")]
        [Authorize]

        public async Task<ActionResult<GetAllSizesResponse>> GetAllSizes([FromBody] GetAllSizesRequest request)
        {
            var sizes = await _context.Sizes.Select(s => new SizeDto
            {
                id = s.sizeId,
                name = s.name,

            }).ToListAsync();

            return Ok(sizes);
        }


        [HttpPost("Get-Size-By-Id")]
        [Authorize]
        public async Task<ActionResult<GetSizeByIdResponse>> GetSizeById([FromBody] GetSizeByIdRequest request)
        {

            if (request.id == Guid.Empty)
            {
                return BadRequest("Size id can't be empty");
            }

            var size = await _context.Sizes.FirstOrDefaultAsync(s => s.sizeId == request.id);

            if (size == null)
            {
                return BadRequest("Invalid size id");
            }

            var response = new GetSizeByIdResponse
            {
                id = size.sizeId,
                name = size.name
            };

            return Ok(response);

        }


        [HttpPut("Update-Size")]
        [Authorize]

        public async Task<ActionResult<UpdateSizeResponse>> UpdateSize([FromBody] UpdateSizeRequest request)
        {
            if(request.id == Guid.Empty || string.IsNullOrEmpty(request.name))
            {
                return BadRequest("All fields are required");
            }

            var size = await _context.Sizes.FirstOrDefaultAsync(s => s.sizeId == request.id);


            if(size == null)
            {
                return BadRequest("Invalid size id");
            }

            size.name = request.name;

            await _context.SaveChangesAsync();


            var response = new UpdateSizeResponse
            {
                id = size.sizeId,
                name = size.name
            };

            return Ok(response);
        }
    }
}
