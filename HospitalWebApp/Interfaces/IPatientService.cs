using HospitalWebApp.Models;
namespace HospitalWebApp.Interfaces;

public interface IPatientService
{
    IEnumerable<Patient> GetAllPatients();
    Patient? GetPatientById(int id);
    void AddPatient(Patient patient);
}