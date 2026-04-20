using System.ComponentModel.DataAnnotations;

namespace WorkshopsConsults.DTOs;

public class RoomDTO (int id, string name, string buildingCode,
                   int floor, int capacity, bool hasProjector,
                   bool isActive)
{
    public int Id { get; set; } = id;
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = name;
    [Required(ErrorMessage = "Building code is required")]
    public string BuildingCode { get; set; } = buildingCode;
    public int Floor { get; set; } = floor;
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; } = capacity;
    public bool HasProjector { get; set; } = hasProjector;
    public bool IsActive { get; set; } = isActive;


}