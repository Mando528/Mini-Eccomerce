namespace Mini_Eccomerce.Dtos.CategoryDtos
{
    public class GetAllCategoriesResponse
    {
        public ICollection<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
    }
}
