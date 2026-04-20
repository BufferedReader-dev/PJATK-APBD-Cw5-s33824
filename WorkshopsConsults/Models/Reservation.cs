namespace WorkshopsConsults.Models;

public class Reservation(int id, int roomId, string orginiserName, 
                         string topic, DateOnly date, TimeOnly startTime,
                         TimeOnly endTime, ReservationStatus status)
{
    public int Id { get; set; } = id;
    public int RoomId { get; set; } = roomId;
    public string OrginiserName { get; set; } = orginiserName;
    public string Topic { get; set; } = topic;
    public DateOnly Date { get; set; } = date;
    public TimeOnly StartTime { get; set; } = startTime;
    public TimeOnly EndTime { get; set; } = endTime;
    public ReservationStatus Status { get; set; } = status;
}