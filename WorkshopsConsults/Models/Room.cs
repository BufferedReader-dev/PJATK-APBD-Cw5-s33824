namespace WorkshopsConsults.Models;

public class Room (int id, string name, string buildingCode,
                   int floor, int capacity, bool hasProjector,
                   bool isActive)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string BuildingCode { get; set; } = buildingCode;
    public int Floor { get; set; } = floor;
    public int Capacity { get; set; } = capacity;
    public bool HasProjector { get; set; } = hasProjector;
    public bool IsActive { get; set; } = isActive;


}