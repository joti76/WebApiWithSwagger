using WebApiWithSwagger.Exceptions;
using WebApiWithSwagger.Models;
using WebApiWithSwagger.Tenancy;

namespace WebApiWithSwagger.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly ITenantContext _tenantContext;

        public CustomerService(AppDbContext context, ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        public List<Customer> GetActiveCustomers()
        {
            return _context.Customers
                .Where(c => c.CompanyId == _tenantContext.CompanyId && c.IsActive)
                .ToList();
        }

        public Customer GetById(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.CompanyId == _tenantContext.CompanyId);

            if (customer == null)
            {
                throw new CustomerNotFoundException(id);
            }

            return customer;
        }

        public Customer Create(string name, string email)
        {
            bool emailExists = _context.Customers.Any(c =>
                c.CompanyId == _tenantContext.CompanyId && c.Email == email);

            if (emailExists)
            {
                throw new DuplicateEmailException(email);
            }

            var customer = new Customer
            {
                Name = name,
                Email = email,
                CompanyId = _tenantContext.CompanyId,
                IsActive = true
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return customer;
        }

        public void Deactivate(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.CompanyId == _tenantContext.CompanyId);

            if (customer == null)
            {
                throw new CustomerNotFoundException(id);
            }

            if (!customer.IsActive)
            {
                throw new CustomerAlreadyInactiveException(id);
            }

            customer.IsActive = false;
            _context.SaveChanges();
        }
        public void Activate(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.CompanyId == _tenantContext.CompanyId);

            if (customer == null)
            {
                throw new CustomerNotFoundException(id);
            }

            if (customer.IsActive)
            {
                throw new CustomerAlreadyActiveException(id);
            }

            customer.IsActive = true;
            _context.SaveChanges();
        }
    }
}
