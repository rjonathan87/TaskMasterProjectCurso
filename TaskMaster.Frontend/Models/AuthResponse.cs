namespace TaskMaster.Frontend.Models
{
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}