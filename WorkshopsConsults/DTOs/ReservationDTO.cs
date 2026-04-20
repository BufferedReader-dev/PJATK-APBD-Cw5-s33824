using System.ComponentModel.DataAnnotations;
using WorkshopsConsults.Models;

namespace WorkshopsConsults.DTOs;

public class ReservationDTO(int id, int roomId, string organiserName, 
                         string topic, DateOnly date, TimeOnly startTime,
                         TimeOnly endTime, ReservationStatus status)
{
    public int Id { get; set; } = id;
    public int RoomId { get; set; } = roomId;
    [Required(ErrorMessage = "Reservation ID is required")]
    public string OrganiserName { get; set; } = organiserName;
    [Required(ErrorMessage = "Organiser name is required")]
    public string Topic { get; set; } = topic;
    public DateOnly Date { get; set; } = date;
    //StartTime <= EndTime is checked in controller
    public TimeOnly StartTime { get; set; } = startTime;
    public TimeOnly EndTime { get; set; } = endTime;
    public ReservationStatus Status { get; set; } = status;
}