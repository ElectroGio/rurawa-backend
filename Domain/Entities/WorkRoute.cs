using Domain.Entities.Base;

namespace Domain.Entities;

public class WorkRoute : DomainObject
{
    public Guid ActivityId { get; private set; }
    public Guid TechnicianId { get; private set; }
    public string AssignedVeredas { get; private set; } // JSON array stored as string
    public int FarmsCount { get; private set; }
    public int FarmersCount { get; private set; }
    public string MapRoute { get; private set; } // JSON for route path on map

    // Navigation properties
    public virtual Activity? Activity { get; private set; }
    public virtual User? Technician { get; private set; }

    public WorkRoute()
    {
    }

    public WorkRoute(Guid activityId, Guid technicianId, string assignedVeredas, int farmsCount, int farmersCount, string mapRoute)
    {
        ActivityId = activityId;
        TechnicianId = technicianId;
        AssignedVeredas = assignedVeredas;
        FarmsCount = farmsCount;
        FarmersCount = farmersCount;
        MapRoute = mapRoute;
    }

    public void UpdateAssignedVeredas(string assignedVeredas)
    {
        AssignedVeredas = assignedVeredas;
    }

    public void UpdateFarmsCount(int farmsCount)
    {
        FarmsCount = farmsCount;
    }

    public void UpdateFarmersCount(int farmersCount)
    {
        FarmersCount = farmersCount;
    }

    public void UpdateMapRoute(string mapRoute)
    {
        MapRoute = mapRoute;
    }
}
