namespace Mini_Eccomerce.Dtos.AttachmentsDtos
{
    public class CreateAttachmentResponse
    {

        public Guid Id { get; set; }

        public string FileName { get; set; }

        public string ContentType { get; set; }

        public DateTime UploadedAt { get; set; }


    }
}
