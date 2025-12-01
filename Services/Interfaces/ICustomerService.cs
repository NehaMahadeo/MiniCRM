using MiniCrm.Models;
using System;
using System.Collections.Generic;

namespace MiniCrm.Services.Interfaces
{
    public interface ICustomerService
    {
        void AddCustomer(Customer customer);
        List<Customer> ListAllCustomers();
        List<Customer> SearchCustomers(string query);
        bool DeleteCustomer(Guid customerId);
        Customer? GetCustomerById(Guid id);
    }
}
