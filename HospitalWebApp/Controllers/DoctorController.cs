using HospitalWebApp.Interfaces;
using HospitalWebApp.Models;
using HospitalWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalWebApp.Controllers;
[Route("doctors")]
public class DoctorController : Controller
{
    IDoctorService doctorService;

    public DoctorController(IDoctorService doctorService)
    {
        this.doctorService = doctorService;
    }

    [HttpGet]
    public IActionResult GetAllDoctors()
    {
        var doctors = doctorService.GetAllDoctors();
        return View(doctors);
    }

    [HttpGet("{id}")]
    public IActionResult GetDoctorById(int id)
    {
        var doctor = doctorService.GetDoctorById(id);
        if(doctor == null)
        {
            return View("NotFound");
        }
        return View(doctor);
    }

    [HttpGet("filter")]
    public IActionResult FilterBySpecialty(string specialty)
    {
        var doctors = doctorService.FilterBySpecialty(specialty);
        return View("GetAllDoctors", doctors); 
    }
    
}