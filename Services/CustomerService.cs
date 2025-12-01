using MiniCrm.Models;
using MiniCrm.Services.Interfaces;
using System.Text.RegularExpressions;

namespace MiniCrm.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly List<Customer> _customers = new();

        public void AddCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));

            if (string.IsNullOrWhiteSpace(customer.Name) || customer.Name.Length < 3)
                throw new ArgumentException("Name must be at least 3 characters long.");

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(customer.Email, emailPattern))
                throw new ArgumentException("Email is not in a valid format.");

            if (!Regex.IsMatch(customer.Phone, @"^\d{9}$"))
                throw new ArgumentException("Phone number must be exactly 9 digits.");

            _customers.Add(customer);
        }

        public List<Customer> ListAllCustomers()
        {
            return _customers.OrderBy(c => c.Name).ToList();
        }

        public List<Customer> SearchCustomers(string query)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));

            query = query.ToLower();
            return _customers
                .Where(c => c.Name.ToLower().Contains(query) || c.Email.ToLower().Contains(query))
                .ToList();
        }

        public bool DeleteCustomer(Guid customerId)
        {
            var cust = _customers.FirstOrDefault(c => c.Id == customerId);
            if (cust == null) return false;
            _customers.Remove(cust);
            return true;
        }

        public Customer? GetCustomerById(Guid id)
        {
            return _customers.FirstOrDefault(c => c.Id == id);
        }
    }
}
