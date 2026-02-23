namespace HospitalWebApp.Models;

public class Doctor
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Specialty { get; set; }
    public required string RoomNumber { get; set; }
}