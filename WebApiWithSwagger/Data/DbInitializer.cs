using WebApiWithSwagger.Models;

namespace WebApiWithSwagger.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Companies.Any()) return;

            var acme = new Company { Id = 1, Name = "Acme Corp" };
            var globex = new Company { Id = 2, Name = "Globex Inc" };

            context.Companies.AddRange(acme, globex);

            context.Customers.AddRange(
                new Customer { Id = 1, Name = "John Doe", Email = "john@acme.com", CompanyId = 1, IsActive = true },
                new Customer { Id = 2, Name = "Alice Brown", Email = "alice@acme.com", CompanyId = 1, IsActive = true },
                new Customer { Id = 3, Name = "Bob Stone", Email = "bob@globex.com", CompanyId = 2, IsActive = true }
            );

            context.SaveChanges();
        }
    }
}
