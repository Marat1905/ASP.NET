using HotChocolate;
using Pcf.GivingToCustomer.Core.Abstractions.Repositories;
using Pcf.GivingToCustomer.Core.Domain;
using Pcf.GivingToCustomer.WebHost.Mappers;
using Pcf.GivingToCustomer.WebHost.Models;
using System;
using System.Threading.Tasks;

namespace Pcf.GivingToCustomer.WebHost.GraphQL;

public class CustomersMutation
{
    public async Task<CustomerResponse> CreateCustomerAsync(
        CreateOrEditCustomerRequest request,
        [Service] IRepository<Customer> customerRepository,
        [Service] IRepository<Preference> preferenceRepository)
    {
        var preferences = await preferenceRepository.GetRangeByIdsAsync(request.PreferenceIds);
        var customer = CustomerMapper.MapFromModel(request, preferences);
        await customerRepository.AddAsync(customer);
        return new CustomerResponse(customer);
    }

    public async Task<CustomerResponse> UpdateCustomerAsync(
        Guid id,
        CreateOrEditCustomerRequest request,
        [Service] IRepository<Customer> customerRepository,
        [Service] IRepository<Preference> preferenceRepository)
    {
        var customer = await customerRepository.GetByIdAsync(id);
        if (customer == null)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("Customer not found")
                    .SetCode("CUSTOMER_NOT_FOUND")
                    .Build());
        }

        var preferences = await preferenceRepository.GetRangeByIdsAsync(request.PreferenceIds);
        CustomerMapper.MapFromModel(request, preferences, customer);

        await customerRepository.UpdateAsync(customer);
        return new CustomerResponse(customer);
    }

    public async Task<bool> DeleteCustomerAsync(
        Guid id,
        [Service] IRepository<Customer> customerRepository)
    {
        var customer = await customerRepository.GetByIdAsync(id);
        if (customer == null) return false;

        await customerRepository.DeleteAsync(customer);
        return true;
    }
}