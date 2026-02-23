using HospitalWebApp.Models;
using HospitalWebApp.Interfaces;
namespace HospitalWebApp.Services;

public class PatientService : IPatientService
{
    List<Patient> patients = new List<Patient>
    {
        new Patient { Id = 1, Name = "John Doe", Age = 45, Diagnosis = "Hypertension", AdmissionDate = DateTime.Now.AddDays(-2) },
        new Patient { Id = 2, Name = "Jane Roe", Age = 32, Diagnosis = "Severe Migraine", AdmissionDate = DateTime.Now.AddDays(-1) },
        new Patient { Id = 3, Name = "Timmy Turner", Age = 8, Diagnosis = "Fractured Radius", AdmissionDate = DateTime.Now },
        new Patient { Id = 4, Name = "Susan Bones", Age = 62, Diagnosis = "Pneumonia", AdmissionDate = DateTime.Now.AddDays(-4) },
        new Patient { Id = 5, Name = "Michael Chang", Age = 28, Diagnosis = "Appendicitis", AdmissionDate = DateTime.Now.AddHours(-5) }
    };

    public IEnumerable<Patient> GetAllPatients()
    {
        return patients;
    }

    public Patient? GetPatientById(int id)
    {
        return patients.FirstOrDefault(p => p.Id == id);
    }

    public void AddPatient(Patient patient)
    {
        int newId = patients.Max(p => p.Id) + 1;
        
        patient.Id = newId;
        patient.AdmissionDate = DateTime.Now;
        
        patients.Add(patient);
    }
}
