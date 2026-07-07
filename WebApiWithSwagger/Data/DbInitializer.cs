using WebApiWithSwagger.Models;

namespace WebApiWithSwagger.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Companies.Any()) return;

            var comp1 = new Company { Id = 1, Name = "Company 1" };
            var comp2 = new Company { Id = 2, Name = "Company 2" };

            context.Companies.AddRange(comp1, comp2);

            context.Customers.AddRange(
                new Customer { Id = 1, Name = "Markus", Email = "markus@comp1.com", CompanyId = 1, IsActive = true },
                new Customer { Id = 2, Name = "Kostas", Email = "kostas@comp1.com", CompanyId = 1, IsActive = true },
                new Customer { Id = 3, Name = "Bob", Email = "bob@comp2.com", CompanyId = 2, IsActive = true }
            );

            context.SaveChanges();
        }
    }
}
