using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Deactivate;

public sealed record DeactivateServiceCommand(Guid Id) : IRequest<ServiceDto>;