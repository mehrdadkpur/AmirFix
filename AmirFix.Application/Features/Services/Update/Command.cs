using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Update;

public sealed record UpdateServiceCommand(Guid Id,
    string Name,
    string? Description) : IRequest<ServiceDto>;