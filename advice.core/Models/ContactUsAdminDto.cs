namespace advice.core.Models
{
    public class ContactUsAdminDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string? AdminReply { get; set; }
        public List<string> FileUrls { get; set; } = new List<string>();
    }
}
