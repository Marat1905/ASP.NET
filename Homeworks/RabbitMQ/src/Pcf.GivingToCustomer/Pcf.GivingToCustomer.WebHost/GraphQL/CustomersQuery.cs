using HotChocolate;
using Pcf.GivingToCustomer.Core.Abstractions.Repositories;
using Pcf.GivingToCustomer.Core.Domain;
using Pcf.GivingToCustomer.WebHost.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pcf.GivingToCustomer.WebHost.GraphQL;

public class CustomersQuery
{
    public async Task<IEnumerable<CustomerResponse>> GetCustomersAsync(
        [Service] IRepository<Customer> repository)
    {
        var customers = await repository.GetAllAsync();
        return customers.Select(c => new CustomerResponse(c)).ToList();
    }

    public async Task<CustomerResponse> GetCustomerByIdAsync(
        Guid id,
        [Service] IRepository<Customer> repository)
    {
        var customer = await repository.GetByIdAsync(id);
        if (customer == null) return null;
        return new CustomerResponse(customer);
    }
}