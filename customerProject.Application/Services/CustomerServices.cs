using System.Collections.Generic;
using customerProject.Domain.Models;

namespace customerProject.Application.Services;

public class CustomerService
{
    private List<Customer> _customer;

    private int _nextId = 1;

    public IEnumerable<Customer>Show()
    {
        return _customer;
    }

    public Customer add(Customer customer)
    {
        Customer.Id
    }

}