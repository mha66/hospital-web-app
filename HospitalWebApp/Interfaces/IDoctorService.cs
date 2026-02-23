using HospitalWebApp.Models;
namespace HospitalWebApp.Interfaces;

public interface IDoctorService
{
    IEnumerable<Doctor> GetAllDoctors();
    Doctor? GetDoctorById(int id);
    IEnumerable<Doctor> FilterBySpecialty(string specialty);
}