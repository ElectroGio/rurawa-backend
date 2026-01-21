using Domain.Entities.Base;

namespace Domain.Entities;

public class WorkZone : DomainObject
{
    public Guid ProjectId { get; private set; }
    public string Name { get; private set; }
    public string Municipality { get; private set; }
    public string Department { get; private set; }
    public string Veredas { get; private set; } // JSON array stored as string
    public string MapCoordinates { get; private set; } // JSON for map polygons/markers

    // Navigation properties
    public virtual Project? Project { get; private set; }

    public WorkZone()
    {
    }

    public WorkZone(Guid projectId, string name, string municipality, string department, string veredas, string mapCoordinates)
    {
        ProjectId = projectId;
        Name = name;
        Municipality = municipality;
        Department = department;
        Veredas = veredas;
        MapCoordinates = mapCoordinates;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }

    public void UpdateMunicipality(string municipality)
    {
        Municipality = municipality;
    }

    public void UpdateDepartment(string department)
    {
        Department = department;
    }

    public void UpdateVeredas(string veredas)
    {
        Veredas = veredas;
    }

    public void UpdateMapCoordinates(string mapCoordinates)
    {
        MapCoordinates = mapCoordinates;
    }
}
