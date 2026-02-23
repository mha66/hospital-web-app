// Import the namespaces where your interfaces and services are located
// (Adjust "HospitalApp" to whatever you named your project)
using HospitalWebApp.Interfaces;
using HospitalWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container for MVC
// This is different from the lab; it tells .NET to support HTML Views, not just API data.
builder.Services.AddControllersWithViews();

// 2. Register your custom services for Dependency Injection
// This ensures that when PatientController asks for IPatientService, it gets the PatientService.
builder.Services.AddSingleton<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

var app = builder.Build();

// 3. Configure the HTTP request pipeline (Middleware)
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

// 4. Map the standard MVC routing pattern
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 5. Start the application
app.Run();