using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Dtos.SizesDtos
{
    public class GetPaginatedProductsRequest
    {

        public PaginRequest paginRequest { get; set; } = new PaginRequest();

        public Guid? CategoryId { get; set; }

        public List<Guid>? Colors { get; set; }

        public List<Guid>? Sizes { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public bool? InStock { get; set; } = false;

    }
}
