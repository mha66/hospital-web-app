using HospitalWebApp.Models;
using HospitalWebApp.Interfaces;
namespace HospitalWebApp.Services;

public class DoctorService : IDoctorService
{
    List<Doctor> doctors = new List<Doctor>
    {
        new Doctor { Id = 1, Name = "Dr. Alice Smith", Specialty = "Cardiology", RoomNumber = "101A" },
        new Doctor { Id = 2, Name = "Dr. Robert Jones", Specialty = "Neurology", RoomNumber = "205B" },
        new Doctor { Id = 3, Name = "Dr. Clara Evans", Specialty = "Pediatrics", RoomNumber = "304C" },
        new Doctor { Id = 4, Name = "Dr. David Lee", Specialty = "Orthopedics", RoomNumber = "412D" },
        new Doctor { Id = 5, Name = "Dr. Sarah Connor", Specialty = "General Practice", RoomNumber = "100A" }
    };

    public IEnumerable<Doctor> GetAllDoctors()
    {
        return doctors;
    }

    public Doctor? GetDoctorById(int id)
    {
        return doctors.FirstOrDefault(dr => dr.Id == id);
    }

    public IEnumerable<Doctor> FilterBySpecialty(string specialty)
    {
        if(string.IsNullOrWhiteSpace(specialty))
        {
            return doctors;
        }
        
        return doctors.Where(dr => dr.Specialty.Equals(specialty, StringComparison.OrdinalIgnoreCase));
    }

}
