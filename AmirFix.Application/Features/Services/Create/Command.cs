using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Create;

public sealed record CreateServiceCommand(
    string Name,
    string? Description) : IRequest<ServiceDto>;