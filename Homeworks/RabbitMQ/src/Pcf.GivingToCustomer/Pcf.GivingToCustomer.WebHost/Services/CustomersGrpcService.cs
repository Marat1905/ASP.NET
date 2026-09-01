using Grpc.Core;
using Pcf.GivingToCustomer.Core.Abstractions.Repositories;
using Pcf.GivingToCustomer.Core.Domain;
using Pcf.GivingToCustomer.WebHost.Mappers;
using Pcf.GivingToCustomer.WebHost.Models;
using Pcf.GivingToCustomer.WebHost.Protos;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Pcf.GivingToCustomer.WebHost.Services;

public class CustomersGrpcService : CustomersGrpc.CustomersGrpcBase
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Preference> _preferenceRepository;

    public CustomersGrpcService(IRepository<Customer> customerRepository,
        IRepository<Preference> preferenceRepository)
    {
        _customerRepository = customerRepository;
        _preferenceRepository = preferenceRepository;
    }

    public override async Task<GetCustomersResponse> GetCustomers(GetCustomersRequest request, ServerCallContext context)
    {
        var customers = await _customerRepository.GetAllAsync();
        var response = new GetCustomersResponse();

        foreach (var customer in customers)
        {
            var dto = new CustomerDto
            {
                Id = customer.Id.ToString(),
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email
            };
            dto.PreferenceIds.AddRange(customer.Preferences.Select(p => p.PreferenceId.ToString()));
            response.Customers.Add(dto);
        }

        return response;
    }

    public override async Task<CustomerDto> GetCustomerById(GetCustomerByIdRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out var id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid Guid"));

        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Customer not found"));

        var dto = new CustomerDto
        {
            Id = customer.Id.ToString(),
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email
        };
        dto.PreferenceIds.AddRange(customer.Preferences.Select(p => p.PreferenceId.ToString()));

        return dto;
    }

    public override async Task<CustomerDto> CreateCustomer(CreateCustomerRequest request, ServerCallContext context)
    {
        var preferenceIds = request.PreferenceIds.Select(Guid.Parse).ToList();
        var preferences = await _preferenceRepository.GetRangeByIdsAsync(preferenceIds);

        var reqModel = new CreateOrEditCustomerRequest
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PreferenceIds = preferenceIds
        };

        var customer = CustomerMapper.MapFromModel(reqModel, preferences);
        await _customerRepository.AddAsync(customer);

        var dto = new CustomerDto
        {
            Id = customer.Id.ToString(),
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email
        };
        dto.PreferenceIds.AddRange(customer.Preferences.Select(p => p.PreferenceId.ToString()));

        return dto;
    }

    public override async Task<DeleteCustomerResponse> DeleteCustomer(DeleteCustomerRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out var id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid Guid"));

        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Customer not found"));

        await _customerRepository.DeleteAsync(customer);
        return new DeleteCustomerResponse { Success = true };
    }
}