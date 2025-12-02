using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.ColorsDtos;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColorsController : ControllerBase
    {

        public readonly EccomerceDbContext _context;

        public ColorsController(EccomerceDbContext context) {

            _context = context;
        }

        [Authorize]
        [HttpPost("CreateColor")]

        public async Task<ActionResult<CreateColorResponse>> CreateColor([FromBody] CreateColorRequest request)
        {
            if (string.IsNullOrEmpty(request.nameAr) || string.IsNullOrEmpty(request.nameEn) || string.IsNullOrEmpty(request.HexColor))
            {
                return BadRequest("All fields are required");
            }

            var color = new Color
            {
                nameAr = request.nameAr,
                nameEn = request.nameEn,
                HexColor = request.HexColor
            };


            await _context.Colors.AddAsync(color);

            await _context.SaveChangesAsync();


            var response = new CreateColorResponse
            {
                colorId = color.colorId,
                nameAr = color.nameAr,
                nameEn = color.nameEn,
                HexColor = color.HexColor

            };

            return Ok(response);

        }

        [Authorize]
        [HttpPost("GetAllColors")]
        public async Task<ActionResult<GetAllColorsResponse>> GetAllColors([FromBody] GetAllColorsRequest request)
        {


            var colors = await _context.Colors.Select(c => new ColorDto
            {
                colorId = c.colorId,
                nameAr = c.nameAr,
                nameEn = c.nameEn,
                HexColor = c.HexColor
            }).ToListAsync();


            return Ok(colors);
        }

        [Authorize]
        [HttpPost("GetColorById")]
        public async Task<ActionResult<GetColorByIdResponse>> GetColorById([FromBody] GetColorByIdRequest request)
        {
            if(request.colorId == Guid.Empty)
            {
                return BadRequest("Color id is required");
            }

            var color = await _context.Colors.FirstOrDefaultAsync(c => c.colorId == request.colorId);

            if(color == null)
            {
                return BadRequest("Invalid color id");
            }

            var response = new GetColorByIdResponse
            {
                colorId = color.colorId,
                nameAr = color.nameAr,
                nameEn = color.nameEn,
                HexColor = color.HexColor
            };

            return Ok(response);
        }

        [Authorize]
        [HttpPut("UpdateColor")]
        public async Task<ActionResult<UpdateColorResponse>> UpdateColor([FromBody] UpdateColorRequest request)
        {

            if(request.colorId == Guid.Empty || string.IsNullOrEmpty(request.nameEn) || string.IsNullOrEmpty(request.HexColor)||string.IsNullOrEmpty(request.nameAr))
            {
                return BadRequest("All fields are required");
            }

            var color = await _context.Colors.FirstOrDefaultAsync(c => c.colorId == request.colorId);

            if(color == null)
            {
                return BadRequest("Invalid color id");
            }

            color.nameEn = request.nameEn;
            color.nameAr = request.nameAr;
            color.HexColor = request.HexColor;

            await _context.SaveChangesAsync();

            var response = new UpdateColorResponse
            {
                colorId = request.colorId,
                nameAr = request.nameAr,
                nameEn = request.nameEn,
                HexColor = request.HexColor
            };


            return Ok(response);
        }

    }
}
