using HospitalWebApp.Interfaces;
using HospitalWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container for MVC
builder.Services.AddControllersWithViews();

// Register custom services for Dependency Injection
// This ensures that when PatientController asks for IPatientService, it gets the PatientService.
builder.Services.AddSingleton<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

var app = builder.Build();

// Configure the HTTP request pipeline (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // Adds security headers for production
    app.UseHsts();
}

app.UseHttpsRedirection();

// Enables the application to serve static files like CSS, JavaScript, and images from the wwwroot folder
app.UseStaticFiles(); 

app.UseRouting();

app.UseAuthorization();

// Map the standard MVC routing pattern
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Start the application
app.Run();