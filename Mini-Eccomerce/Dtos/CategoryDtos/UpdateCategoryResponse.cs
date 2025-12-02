namespace Mini_Eccomerce.Dtos.CategoryDtos
{
    public class UpdateCategoryResponse
    {
        public Guid categoryId { get; set; }

        public string nameEn { get; set; } = string.Empty;

        public string nameAr { get; set; } = string.Empty;
    }
}
