namespace advice.core.Models
{
    public class ContactUsDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string Message { get; set; } = null!;

        public IFormFileCollection? Files { get; set; }
    }
}
