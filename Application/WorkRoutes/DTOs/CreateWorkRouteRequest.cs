namespace Application.WorkRoutes.DTOs;

public sealed record CreateWorkRouteRequest(
    Guid ActivityId,
    Guid TechnicianId,
    string AssignedVeredas,
    int FarmsCount,
    int FarmersCount,
    string MapRoute
);
