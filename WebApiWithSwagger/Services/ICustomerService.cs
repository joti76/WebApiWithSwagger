using WebApiWithSwagger.Models;

namespace WebApiWithSwagger.Services
{
    public interface ICustomerService
    {
        List<Customer> GetActiveCustomers();
        Customer GetById(int id);
        Customer Create(string name, string email);
        void Deactivate(int id);

        void Activate(int id);
    }
}
