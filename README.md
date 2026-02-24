# City General Hospital - MVC Web Application

A simple ASP.NET Core MVC web application built to manage hospital records. This project was developed as a learning assignment to demonstrate the implementation of the Model-View-Controller (MVC) architecture, Dependency Injection, and Razor Views in .NET.

## 🖼️ Screenshots
<img style="width: 70%; height: auto;" alt="image" src="https://github.com/user-attachments/assets/a97d0f0b-38de-43bc-b5eb-b427ffe4202d" />
<img style="width: 70%; height: auto;" alt="image" src="https://github.com/user-attachments/assets/5fcb6e4a-34fc-48e0-b3c7-08a636aa2dea" />
<img style="width: 70%; height: auto;" src="https://github.com/user-attachments/assets/2cc3ad6e-6e1f-4210-9fdf-d86f2ff36088" />
<img style="width: 70%; height: auto;" src="https://github.com/user-attachments/assets/8541fc35-c783-4d26-b35d-24ca2a7d2a7f" />
<img style="width: 70%; height: auto;" src="https://github.com/user-attachments/assets/c6ee2163-5a56-4635-a407-9f1e8a1a88af" />


## 🌟 Features

* **Patient Management Portal:**
  * View a complete directory of all admitted patients.
  * View detailed profiles for individual patients (Age, Diagnosis, Admission Date).
  * Admit new patients into the system using a web form.
* **Staff Directory Portal:**
  * View a list of all hospital doctors and their room numbers.
  * Filter the doctor directory dynamically by medical specialty.
  * View detailed doctor profiles.
* **Custom Error Handling:** Includes a user-friendly custom 404 "Not Found" page when attempting to access invalid patient or doctor records.

## 💻 Technologies Used

* **C# / .NET Core:** The primary backend framework.
* **ASP.NET Core MVC:** Architectural pattern for separating data (Models), UI (Views), and request routing (Controllers).
* **Razor Pages (.cshtml):** HTML templating engine for rendering dynamic views.
* **Bootstrap:** CSS framework for responsive tables, forms, and layout styling (included via the standard .NET MVC template).

## 📂 Project Structure

* `Models/`: Contains the data schemas (`Patient.cs`, `Doctor.cs`).
* `Interfaces/`: Contains contracts for the data services (`IPatientService.cs`, `IDoctorService.cs`) to ensure loose coupling.
* `Services/`: Contains the implementation of the interfaces using in-memory lists acting as a mock database. Registered as Singletons in `Program.cs`.
* `Controllers/`: Handles incoming HTTP GET/POST requests and coordinates between Services and Views (`PatientController.cs`, `DoctorController.cs`, `HomeController.cs`).
* `Views/`: Contains the Razor HTML files, organized by controller name.

## 🚀 Getting Started

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
* A code editor like [Visual Studio Code](https://code.visualstudio.com/) with the "C# Dev Kit" extension.

### Installation & Running Locally

1. **Clone or download the repository** to your local machine.
2. **Open a terminal** and navigate to the root folder of the project (where the `.csproj` file is located).
3. **Build the project** to ensure all dependencies are resolved:
   ```bash
   dotnet build
   ```
4. **Run the application**
   ```bash
   dotnet run
   ```
5. **Open your browser** and navigate to the local URL provided in the terminal output (typically http://localhost:5000 or https://localhost:5001).

## 📡 Endpoints Overview
### Patients Portal (/Patient)

* GET /Patient (or /Patient/Index) - Displays the patient directory.

* GET /Patient/Details/{id} - Displays details for a specific patient.

* GET /Patient/Create - Renders the form to admit a new patient.

* POST /Patient/Create - Submits the form data and adds the patient to the system.

### Doctors Portal (/Doctor)

* GET /Doctor (or /Doctor/Index) - Displays the doctor directory. Accepts an optional ?specialty= query parameter to filter results.

* GET /Doctor/GetDoctorByID/{id} - Displays details for a specific doctor.
