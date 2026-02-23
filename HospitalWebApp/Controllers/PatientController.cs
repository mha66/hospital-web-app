using HospitalWebApp.Interfaces;
using HospitalWebApp.Models;
using HospitalWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalWebApp.Controllers;

[Route("patients")]
public class PatientController : Controller
{
    IPatientService patientService;

    public PatientController(IPatientService patientService)
    {
        this.patientService = patientService;
    }

    [HttpGet]
    public IActionResult GetAllPatients()
    {
        var patients = patientService.GetAllPatients();
        return View(patients);
    }

    [HttpGet("{id}")]
    public IActionResult GetPatientById(int id)
    {
        var patient = patientService.GetPatientById(id);
        if(patient == null)
        {
            return View("NotFound");
        }
        return View(patient);
    }

    [HttpGet("add")] 
    public IActionResult AddPatient()
    {
        return View(); 
    }

   [HttpPost("add")]
    public IActionResult AddPatient(Patient newPatient)
    {
        if (ModelState.IsValid)
        {
            patientService.AddPatient(newPatient);

            return RedirectToAction("GetAllPatients"); 
        }

        return View(newPatient); 
    }
    
}