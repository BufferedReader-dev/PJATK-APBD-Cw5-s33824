using System.Linq.Expressions;
using System.Runtime.InteropServices.ComTypes;
using WorkshopsConsults.DTOs;
using WorkshopsConsults.Models;

namespace WorkshopsConsults.Controllers;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> Reservations =
    [
        new Reservation(1, 1, "John", "AI",
            new DateOnly(2026, 3, 1),
            new TimeOnly(10, 0, 0),
            new TimeOnly(11, 30, 0),
            ReservationStatus.Confirmed
        ),
        new Reservation(2, 2, "Lucy", "Database",
            new DateOnly(2026, 3, 1),
            new TimeOnly(12, 0, 0),
            new TimeOnly(13, 30, 0),
            ReservationStatus.Cancelled
        ),
        new Reservation(3, 3, "Albert", "Calculus",
            new DateOnly(2027, 3, 1),
            new TimeOnly(14, 0, 0),
            new TimeOnly(15, 30, 0),
            ReservationStatus.Planned
        ),
        new Reservation(4, 1, "Roman", "Discrete maths",
            new DateOnly(2026, 3, 1),
            new TimeOnly(16, 0, 0),
            new TimeOnly(17, 30, 0),
            ReservationStatus.Cancelled
        ),
        new Reservation(5, 5, "Vasyl", "Yoga",
            new DateOnly(2026, 3, 1),
            new TimeOnly(18, 0, 0),
            new TimeOnly(19, 30, 0),
            ReservationStatus.Planned
        )
    ];

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        if (id == 0)
        {
            return BadRequest("Minimal id is 1");
        }
        Reservation? r = Reservations.FirstOrDefault( r => r.Id == id);
        if (r == null)
        {
            return BadRequest("No reservation with such id");
        }
        
        return Ok( 
            new ReservationDTO(
                r.Id,
                r.RoomId,
                r.OrginiserName,
                r.Topic,
                r.Date,
                r.StartTime,
                r.EndTime,
                r.Status)
            );
    }

    [HttpGet]
    public IActionResult Get
    (
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservs = Reservations;
        if (date != null)
        {
            var broker = reservs.Where(r => r.Date == date).ToList();
            if (broker.Count == 0)
            {
                return BadRequest("No reservation with such date");
            }
            reservs = broker;
        }

        if (!string.IsNullOrEmpty(status))
        {
            ReservationStatus enumStatus;
            try
            {
                 enumStatus =
                    (ReservationStatus)Enum.Parse(typeof(ReservationStatus), status);
            }
            catch (System.ArgumentException e)
            {
                return BadRequest("Bad status");
            }
            reservs = reservs.Where(r => r.Status == enumStatus);
        }

        if (roomId != null)
        {
            reservs = reservs.Where(r => r.RoomId == roomId);
        }
        
        return Ok(
            reservs.Select( r=>
            new ReservationDTO(
                r.Id,
                r.RoomId,
                r.OrginiserName,
                r.Topic,
                r.Date,
                r.StartTime,
                r.EndTime,
                r.Status)
        )
            );
    }

    [HttpPost]
    public IActionResult AddNew
    (
        [FromQuery] int roomId,
        [FromQuery] string organiserName,
        [FromQuery] string topic,
        [FromQuery] DateOnly date,
        [FromQuery] TimeOnly startTime,
        [FromQuery] TimeOnly endTime,
        [FromQuery] String status
    )
    {
        if (RoomsController.Rooms.All(r => r.Id != roomId))
        {
            return BadRequest("No room with such id");
        }

        if (!RoomsController.Rooms.First(r => r.Id == roomId).IsActive)
        {
            return BadRequest("Can't create reservation for an inactive room");
        }
        
        if (!ValidateTime(startTime,endTime))
        {
            return BadRequest("Start time can't be later than end time");
        }        

        ReservationStatus enumStatus;
        try
        {
             enumStatus = (ReservationStatus)Enum.Parse(typeof(ReservationStatus), status);
        }
        catch (System.ArgumentException)
        {
            return BadRequest("Illegal status");
        }
        
        
    
        var resDto = 
            new ReservationDTO(
                Reservations.Count + 1,
                roomId,
                organiserName,
                topic,
                date,
                startTime,
                endTime,
                enumStatus
        );

        Reservation? overlapping = Reservations.FirstOrDefault(r =>
            r.RoomId == roomId && ReservationsOverlap
        (
            r.Date, date, r.StartTime, r.EndTime, startTime, endTime
        ));
        
        if (overlapping != null)
        {
            return BadRequest("Overlapping reservation with id " + overlapping.Id + " found");
        }
        
        
        Reservations.Add
            (
                new Reservation
                    (
                        resDto.Id,
                        resDto.RoomId,
                        resDto.OrganiserName,
                        resDto.Topic,
                        resDto.Date,
                        resDto.StartTime,
                        resDto.EndTime,
                        resDto.Status));
        
        return Created();
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(
        [FromRoute] int id,
        [FromQuery] int roomId,
        [FromQuery] string organiserName,
        [FromQuery] string topic,
        [FromQuery] DateOnly date,
        [FromQuery] TimeOnly startTime,
        [FromQuery] TimeOnly endTime,
        [FromQuery] string status)
    {
        
         
        
        ReservationStatus enumStatus;
        try
        {
            enumStatus = (ReservationStatus)Enum.Parse(typeof(ReservationStatus), status);
        }
        catch (System.ArgumentException)
        {
            return BadRequest("Illegal status");
        }

        if (!ValidateTime(startTime,endTime))
        {
            return BadRequest("Start time can't be later than end time");
        } 
        
        var resDto = new ReservationDTO(
            id,
            roomId,
            organiserName,
            topic,
            date,
            startTime,
            endTime,
            enumStatus
        );

        var newReservation = new Reservation
        (
            resDto.Id,
            resDto.RoomId,
            resDto.OrganiserName,
            resDto.Topic,
            resDto.Date,
            resDto.StartTime,
            resDto.EndTime,
            enumStatus
        );
        
        int index = Reservations.FindIndex(r => r.Id == id);
        if (index == -1)
        {
            return BadRequest("No reservations with such id");
        }
        
        Reservation? overlapping = Reservations.FirstOrDefault(r =>
            r.RoomId == roomId && ReservationsOverlap
        (
            r.Date, resDto.Date, r.StartTime, r.EndTime, resDto.StartTime, resDto.EndTime
        ));
        
        if (overlapping != null)
        {
            return BadRequest("Overlapping reservation with id " + overlapping.Id + " found");
        }
        Reservations[index] = newReservation;

        return NoContent();

    }

    private bool ValidateTime(TimeOnly startTime, TimeOnly endTime)
    {
        return startTime.CompareTo(endTime) < 0;
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reserv = Reservations.FirstOrDefault(e => e.Id == id);

        if (reserv is null)
        {
            return NotFound($"Reservation with id {id} not found");
        }
        
        Reservations.Remove(reserv);
        
        return NoContent();
    }

    private bool ReservationsOverlap(DateOnly date1, DateOnly date2, TimeOnly start1, TimeOnly end1,
        TimeOnly start2, TimeOnly end2)
    {
        

        if (date1.Equals(date2))
        {
            if (start1 <= end2 && start2 <= end1)
            {
                return true;
            }
        }

        return false;
    }
}