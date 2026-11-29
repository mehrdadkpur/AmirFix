
using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Activate;

public sealed record ActivateServiceCommand(Guid Id) : IRequest<ServiceDto>;