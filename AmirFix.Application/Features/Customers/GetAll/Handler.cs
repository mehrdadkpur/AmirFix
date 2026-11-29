using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.GetAll;

public sealed class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly ICustomerRepository _repository;
    public GetAllCustomersHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _repository.GetAllAsync(cancellationToken);

        return customers.Select(x => x.ToDto()).ToList();
    }
}