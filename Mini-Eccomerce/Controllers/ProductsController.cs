using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Data;
using Mini_Eccomerce.Dtos.ProductsDtos;
using Mini_Eccomerce.Dtos.SizesDtos;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        public readonly EccomerceDbContext _context;
        public ProductsController(EccomerceDbContext context)
        {
            _context = context;
        }


        [HttpPost("Create-Product")]
        [Authorize]

        public async Task<ActionResult<CreateProductResponse>> CreateProduct([FromBody] CreateProductRequest request)
        {
            
            var category  = await _context.Categories.FindAsync(request.categoryId);
            if (category == null) {
                return BadRequest("Invalid category id");
            }

            var image = await _context.Images.FindAsync(request.ImageId);

            if (image == null) { 
                return BadRequest("Invalid image id");
            }

            var colorsIds = request.colors.Select(c => c.colorId).ToList();
            var colors = await _context.Colors.Where(c => colorsIds.Contains(c.colorId)).ToListAsync();
            if(colors.Count != request.colors.Count)
            {
                return BadRequest("One or more color ids are invalid");
            }

            var sizes = await _context.Sizes.Where(s => request.sizes.Contains(s.sizeId)).ToListAsync();
            if(sizes.Count != request.sizes.Count)
            {
                return BadRequest("One or more sizes ids are invalid");
            }


            var product = new Product
            {
                categoryId = request.categoryId,
                nameAr = request.nameAr,
                nameEn = request.nameEn,
                descriptionAr = request.descriptionAr,
                descriptionEn = request.descriptionEn,
                ImageId = request.ImageId,
                price = request.price,
                quantity = request.quantity 
            };

            await _context.Products.AddAsync(product);


            foreach (var color in request.colors)
            {

                var productColor = new ProductColors
                {
                    ProductId = product.productId,
                    ColorId = color.colorId,
                    ImageId = color.ImageId,
                };

                await _context.ProductColors.AddAsync(productColor);
            }


            foreach(var size in request.sizes)
            {
                var productSize = new ProductSize { 
                    
                    productId = product.productId,
                    sizeId = size
                };

                await _context.ProductSizes.AddAsync(productSize);
            }

            await _context.SaveChangesAsync();


            var response = new CreateProductResponse
            {
                id = product.productId,
                nameEn = product.nameEn,
                nameAr = product.nameAr,
                descriptionEn = product.descriptionEn,
                descriptionAr = product.descriptionAr,
                price = product.price,
                quantity = product.quantity,
                categoryId = product.categoryId,
                ImageId = product.ImageId,

                productColors = request.colors.Select(c => {

                    var colorData = colors.FirstOrDefault(x => x.colorId == c.colorId);

                    return new ProductColorImageDto
                    {
                        colorId = c.colorId,
                        nameEn = colorData.nameEn,
                        nameAr = colorData.nameAr,
                        HexColor = colorData.HexColor,
                        ImageId = c.ImageId
                    };
                }).ToList(),

                productSizes = sizes.Select(s => new SizeDto
                {
                    id = s.sizeId,
                    name = s.name
                }).ToList(),



            };


            return Ok(response);


            
        }


        [HttpPost("Get-Product-By-Id")]
        [Authorize]
        public async Task<ActionResult<GetProductByIdResponse>> GetProductById([FromBody] GetProductByIdRequest request)
        {

            var product = await _context.Products.Include(p=>p.productColors)
                .ThenInclude(pc=>pc.Color)
                .Include(p=>p.productColors)
                .ThenInclude(pc=>pc.Image)
                .Include(p=>p.productSizes)
                .ThenInclude(ps=>ps.Size)
                .FirstOrDefaultAsync(p => p.productId == request.id);


            var response = new GetProductByIdResponse
            {
                id = product.productId,
                nameEn = product.nameEn,
                nameAr = product.nameAr,
                descriptionEn = product.descriptionEn,
                descriptionAr = product.descriptionAr,
                price = product.price,
                quantity = product.quantity,
                categoryId = product.categoryId,
                ImageId = product.ImageId,

                productColors = product.productColors.Select(pc => new ProductColorImageDto
                {
                    colorId = pc.Color.colorId,
                    nameEn = pc.Color.nameEn,
                    nameAr = pc.Color.nameAr,
                    HexColor = pc.Color.HexColor,
                    ImageId = pc.ImageId
                }).ToList(),

                productSizes = product.productSizes.Select(ps => new SizeDto
                {
                    id = ps.Size.sizeId,
                    name = ps.Size.name
                }).ToList(),

            };


            return Ok(response);

        }


        [HttpPost("Get-Paginated-Products")]
        [Authorize]

        public async Task<ActionResult<GetPaginatedProductsResponse>> GetPaginatedProducts([FromBody] GetPaginatedProductsRequest request)
        {

            var query = await _context.Products
                .Include(p => p.productColors)
                .ThenInclude(pc => pc.Color)
                .Include(p => p.productColors)
                .ThenInclude(pc => pc.Image)
                .Include(p => p.productSizes)
                .ThenInclude(ps => ps.Size)
                .ToListAsync();


            if (request.CategoryId.HasValue)
            {

                var category = await _context.Categories.FindAsync(request.CategoryId.Value);
                if (category == null)
                {
                    return BadRequest("Invalid category id");
                }

                query = query.Where(q => q.categoryId == request.CategoryId.Value).ToList();
            }



            if (request.Colors != null && request.Colors.Any())
            {
                var colors = await _context.Colors.Where(c => request.Colors.Contains(c.colorId)).ToListAsync();
                if (colors.Count != request.Colors.Count)
                {
                    return BadRequest("One or more color ids are invalid");
                }

                query = query.Where(q => q.productColors.Any(pc => request.Colors.Contains(pc.ColorId))).ToList();
            }

            if (request.Sizes != null && request.Sizes.Any())
            {
                var sizes = await _context.Sizes.Where(s => request.Sizes.Contains(s.sizeId)).ToListAsync();
                if (sizes.Count != request.Sizes.Count)
                {
                    return BadRequest("One or more size ids are invalid");
                }
                query = query.Where(q => q.productSizes.Any(ps => request.Sizes.Contains(ps.sizeId))).ToList();
            }


            if (request.MinPrice.HasValue)
            {
                query = query.Where(q => q.price >= request.MinPrice.Value).ToList();
            }


            if (request.MaxPrice.HasValue)
            {
                query = query.Where(q => q.price <= request.MaxPrice.Value).ToList();
            }

            if (request.InStock == true)
            {

                query = query.Where(q => q.quantity > 0).ToList();
            }


            if (request.paginRequest.getAll != true)
            {
                query = query
                    .Skip((request.paginRequest.PageNumber - 1) * request.paginRequest.PageSize)
                    .Take(request.paginRequest.PageSize)
                    .ToList();
            }

            var response = new GetPaginatedProductsResponse
            {
                paginInfo = new PaginInfo
                {

                    PageNumber = request.paginRequest.PageNumber,
                    PageSize = request.paginRequest.PageSize,
                    ItemsCount = query.Count,
                    TotalPages = (int)Math.Ceiling((double)query.Count / request.paginRequest.PageSize)
                },

                products = query.Select(product => new ProductDto
                {
                    id = product.productId,
                    nameEn = product.nameEn,
                    nameAr = product.nameAr,
                    descriptionEn = product.descriptionEn,
                    descriptionAr = product.descriptionAr,
                    price = product.price,
                    quantity = product.quantity,
                    categoryId = product.categoryId,
                    ImageId = product.ImageId,
                    productColors = product.productColors.Select(pc => new ProductColorImageDto
                    {
                        colorId = pc.Color.colorId,
                        nameEn = pc.Color.nameEn,
                        nameAr = pc.Color.nameAr,
                        HexColor = pc.Color.HexColor,
                        ImageId = pc.ImageId
                    }).ToList(),
                    productSizes = product.productSizes.Select(ps => new SizeDto
                    {
                        id = ps.Size.sizeId,
                        name = ps.Size.name
                    }).ToList(),
                }).ToList()
            };

            return Ok(response);
        }
        }
}
