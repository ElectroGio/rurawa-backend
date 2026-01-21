using Application.Abstractions.Messaging;

namespace Application.WorkRoutes.Commands.CreateWorkRoute;

public record CreateWorkRouteCommand(
    Guid ActivityId,
    Guid TechnicianId,
    string AssignedVeredas,
    int FarmsCount,
    int FarmersCount,
    string MapRoute) : ICommand<Guid>;
