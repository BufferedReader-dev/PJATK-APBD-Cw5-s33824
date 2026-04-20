using Microsoft.AspNetCore.Http.HttpResults;
using WorkshopsConsults.DTOs;
using WorkshopsConsults.Models;

namespace WorkshopsConsults.Controllers;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    public static List<Room> Rooms =
    [
        new Room (1, "B101", "B", 1,
            22, true, true),
        new Room (2, "B102", "B", 1,
            21, true, true),
        new Room (3, "B201", "B", 2,
            21, true, true),
        new Room (4, "B202", "B", 2,
            22, false, true),
        new Room (5, "B102", "B", 1,
            21, true, true),
        new Room (6, "B01", "B", 0,
            16, true, true)
        
    ];
    
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (Rooms.All(r => r.Id != id))
        {
            return BadRequest("No room with such id");
        }
        return Ok(Rooms.Where(r => r.Id == id).Select
            (r => new RoomDTO
                (
                    r.Id, r.Name, r.BuildingCode, r.Floor,
                    r.Capacity,
                    r.HasProjector, r.IsActive
                )
            )
        );
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingCode([FromRoute] string buildingCode)
    {
        string code = buildingCode;
        
        if (Rooms.All(r => r.BuildingCode != code))
        {
            return BadRequest("No such building");
        }
        return Ok(
            Rooms.Where(r => r.BuildingCode == code).
                Select(r => new RoomDTO
                (
                    r.Id, r.Name, r.BuildingCode, r.Floor,
                    r.Capacity,
                    r.HasProjector, r.IsActive
                )
                )
            );
    }

    [HttpGet]
    public IActionResult Get([FromQuery]int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery]bool? activeOnly)
    {
        IEnumerable<Room> query = Rooms;
        if (minCapacity != null)
        {
            query = Rooms.Where(r => r.Capacity >= minCapacity).Select(r => r);
        }
        
        if (hasProjector != null)
        {
            query = query.Where(r => r.HasProjector == hasProjector).Select(r => r);
        }
        
        if (activeOnly != null && activeOnly == true)
        {
            query = query.Where(r => r.IsActive == true).Select(r => r);
        }

        IEnumerable<RoomDTO> res = query.Select(r => new RoomDTO
        (
            r.Id, r.Name, r.BuildingCode, r.Floor,
            r.Capacity,
            r.HasProjector, r.IsActive
        )); 
        
        return Ok(res);
    }

    [HttpPost("[controller]")]
    public IActionResult AddRoom(
        [FromQuery] string name,
        [FromQuery] string buildingCode,
        [FromQuery] int floor,
        [FromQuery] int capacity,
        [FromQuery] bool hasProjector,
        [FromQuery] bool isActive)
    {
        
        RoomDTO roomDto = new RoomDTO
        (
            Rooms.Count + 1, name, buildingCode, floor, capacity, hasProjector, isActive
        );
        
        Rooms.Add(new Room(roomDto.Id, roomDto.Name, roomDto.BuildingCode, roomDto.Floor, roomDto.Capacity, hasProjector, isActive));
        return Created();
    }
    
    [HttpPut("[controller]/{id:int}")]
    public IActionResult PutRoom(
        [FromRoute] int id,
        [FromQuery] string name,
        [FromQuery] string buildingCode,
        [FromQuery] int floor,
        [FromQuery] int capacity,
        [FromQuery] bool hasProjector,
        [FromQuery] bool isActive)
    {
        
        int index = Rooms.FindIndex(r => r.Id == id);
        if (index == -1)
        {
            return BadRequest("No room with such id");
        }
        
        RoomDTO roomDto = new RoomDTO
        (
            id, name, buildingCode, floor, capacity, hasProjector, isActive
        );
        
        Rooms[index] = 
        new Room(roomDto.Id,
            roomDto.Name,
            roomDto.BuildingCode,
            roomDto.Floor,
            roomDto.Capacity, hasProjector, isActive);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        if (ReservationsController.Reservations.Any(r => r.RoomId == id))
        {
            return Conflict("Room with existing reservation can't be removed");
        }

        int index = Rooms.FindIndex(r => r.Id == id);
        if (index == -1)
        {
            return Conflict("No room with such id");
        }
        
        Rooms.RemoveAt(id);
        return NoContent();
    }
    
}
