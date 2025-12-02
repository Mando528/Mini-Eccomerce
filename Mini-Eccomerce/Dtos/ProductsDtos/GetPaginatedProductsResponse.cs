using Mini_Eccomerce.Models;
using System.Collections;

namespace Mini_Eccomerce.Dtos.ProductsDtos
{
    public class GetPaginatedProductsResponse
    {
        public ICollection<ProductDto> products { get; set; } = new List<ProductDto>();

        public PaginInfo paginInfo { get; set; }
    }
}
