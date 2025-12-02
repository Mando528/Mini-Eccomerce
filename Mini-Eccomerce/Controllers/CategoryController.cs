using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.CategoryDtos;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        public readonly EccomerceDbContext _context;

        public CategoryController(EccomerceDbContext context)
        {
            _context = context;
        }


        [Authorize]
        [HttpPost("CreateCategory")]
        public async Task<ActionResult<CreateCategoryResponse>> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            if(string.IsNullOrEmpty(request.nameAr) || string.IsNullOrEmpty(request.nameEn))
            {
                return BadRequest("Category name in both languages are required");
            }

            var category = new Category()
            {
                nameAr = request.nameAr,
                nameEn  =   request.nameEn
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            var response = new CreateCategoryResponse()
            {
                categoryId = category.categoryId,
                nameAr = category.nameAr,
                nameEn = category.nameEn
            };


            return Ok(response);
            
        }

        [Authorize]
        [HttpPost("GetAllCategories")]

        public async Task<ActionResult<GetAllCategoriesResponse>> GetAllCategories([FromBody] GetAllCategoriesRequest request)
        {
            var categories = await _context.Categories.ToListAsync();


            var response = categories.Select(c => new CategoryDto
            {
                categoryId = c.categoryId,
                nameAr = c.nameAr,
                nameEn = c.nameEn
            }).ToList();

            return Ok(response);
        }


        [Authorize]
        [HttpPost("GetCategoryById")]

        public async Task<ActionResult<GetCategoryByIdResponse>> GetCategoryByid([FromBody] GetCategoryByIdRequest request)
        {
            if(request.categoryId == Guid.Empty)
            {
                return BadRequest("Category id is required");
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c => c.categoryId == request.categoryId);
            

            if(category == null)
            {
                return BadRequest("Invalid category id");
            }

            var response = new GetCategoryByIdResponse()
            {
                categoryId = category.categoryId,
                nameAr = category.nameAr,
                nameEn = category.nameEn
            };

            return Ok(response);

        }

        [Authorize]
        [HttpPut("UpdateCategory")]
        public async Task<ActionResult<UpdateCategoryResponse>> UpdateCategory([FromBody] UpdateCategoryRequest request)
        {
            if(request.categoryId == Guid.Empty)
            {
                return BadRequest("Category id is required");
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c => c.categoryId == request.categoryId);
            if(category == null)
            {
                return BadRequest("Invalid category id");
            }

            category.nameEn = request.nameEn;
            category.nameAr = request.nameAr;

            await _context.SaveChangesAsync();

            var response = new UpdateCategoryResponse
            {
                categoryId = category.categoryId,
                nameAr = category.nameAr,
                nameEn = category.nameEn

            };

            return Ok(response);
        }
    } 
}
