using MediatR;
using AmirFix.Application.Features.Services.Common;
namespace AmirFix.Application.Features.Services.GetById;

public sealed record GetServiceByIdQuery(Guid Id) : IRequest<ServiceDto?>;