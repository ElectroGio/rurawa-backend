using Application.Abstractions.Messaging;

namespace Application.WorkZones.Commands.CreateWorkZone;

public record CreateWorkZoneCommand(
    Guid ProjectId,
    string Name,
    string Municipality,
    string Department,
    string Veredas,
    string MapCoordinates) : ICommand<Guid>;
