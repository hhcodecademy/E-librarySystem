namespace E_librarySystem.BLL.DTOs
{
    public record LogInDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }

    }
}
