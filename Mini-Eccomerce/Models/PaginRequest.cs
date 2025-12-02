namespace Mini_Eccomerce.Models
{
    public class PaginRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public bool getAll { get; set; } = false;
    }
}
