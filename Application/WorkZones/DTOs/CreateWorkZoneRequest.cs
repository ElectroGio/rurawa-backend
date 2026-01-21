namespace Application.WorkZones.DTOs;

public sealed record CreateWorkZoneRequest(
    Guid ProjectId,
    string Name,
    string Municipality,
    string Department,
    string Veredas,
    string MapCoordinates
);
