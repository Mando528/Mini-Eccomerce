namespace Mini_Eccomerce.Dtos.AttachmentsDtos
{
    public class CreateAttachmentRequest
    {
        public IFormFile File { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

    }
}
