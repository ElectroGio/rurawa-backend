namespace Application.WorkRoutes.DTOs;

public sealed record WorkRouteResponse(
    Guid Id,
    Guid ActivityId,
    Guid TechnicianId,
    string AssignedVeredas,
    int FarmsCount,
    int FarmersCount,
    string MapRoute,
    TechnicianInfo? Technician
);

public sealed record TechnicianInfo(
    Guid Id,
    string FirstName,
    string LastName,
    string Email
);
