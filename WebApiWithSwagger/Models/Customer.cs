namespace WebApiWithSwagger.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
