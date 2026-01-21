namespace Application.WorkZones.DTOs;

public sealed record WorkZoneResponse(
    Guid Id,
    Guid ProjectId,
    string Name,
    string Municipality,
    string Department,
    string Veredas,
    string MapCoordinates
);
