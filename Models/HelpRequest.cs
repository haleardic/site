namespace TrendSayfam.Models
{
    public class HelpRequest
    {
        public int Id { get; set; }
        public string Topic { get; set; } = "";
        public string Email { get; set; } = "";
        public string? OrderNumber { get; set; }
        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Subject { get; set; } = "";
    }
}
