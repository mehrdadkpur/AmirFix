using MediatR;
using AmirFix.Application.Features.Services.Common;
namespace AmirFix.Application.Features.Services.GetAll;

public sealed record GetAllServicesQuery() : IRequest<IReadOnlyList<ServiceDto>>;