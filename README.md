# TodoList App

## Introduction

**TodoList** full Todo application built with **ASP.NET Core MVC** and **SQLite** as the database backend. It leverages **Entity Framework Core** for data access, providing seamless **CRUD** (Create, Read, Update, Delete) operations with robust **validation** and **JWT-based authentication** for secure user sessions. The frontend incorporates **Blazor** components for interactive, dynamic views, blending server-side rendering with client-side interactivity for a responsive user experience.

This app allows users to manage their todo lists effortlessly: register/login securely, add/edit/delete tasks, and track progress—all while maintaining data integrity and security best practices.

<img width="1917" height="639" alt="image" src="https://github.com/user-attachments/assets/c3c3d8cc-1390-40fe-b9d2-59e77ad98fbe" />


### Key Features
- **User Authentication & Authorization**: JWT tokens for secure login/register, with role-based access if extended.
- **CRUD Operations**: Full todo item management with Entity Framework.
- **Data Validation**: FluentValidation or Data Annotations for input sanity.
- **Blazor Integration**: Interactive UI components for todo views (e.g., real-time editing).
- **Lightweight Database**: SQLite for easy setup and portability—no external server required.
- **Responsive Design**: Bootstrap or similar for mobile-friendly interfaces.

## Prerequisites

Before running the app, ensure you have the following installed:

- **.NET SDK** (version 6.0 or later; recommended: 8.0+). Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download).
- **Git** for cloning the repository. Download from [git-scm.com](https://git-scm.com).
- **Visual Studio** (2022+) or **VS Code** with C# extension (optional, for IDE support).
- **EF Core Tools**: Install globally via `dotnet tool install --global dotnet-ef` (for database migrations).

No additional database server is needed—SQLite handles everything in a single file.

## Getting Started

### 1. Download/Clone the Project
Clone the repository to your local machine using Git:

```bash
git clone https://github.com/MUWAFAKHELAL/TodoListApp.git
cd TodoListApp
```

Alternatively, download the ZIP from the GitHub repo page and extract it.

### 2. Restore Dependencies
Open a terminal in the project root and restore NuGet packages:

```bash
dotnet restore
```

### 3. Update the Database
The app uses **Entity Framework Core** with **SQLite**. Migrations are stored in the `Data/Migrations` folder. To set up or restart the database from scratch:

1. Ensure your `appsettings.json` has the correct connection string (SQLite file will be created automatically):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Data Source=todolist.db"
     }
   }
   ```
   
2. Apply migrations to create/update the database:
   ```bash
   dotnet ef database update
   ```
   - This generates the `todolist.db` file in the project root (or output directory) with tables for users, todos, etc.
   - If no migrations exist, add an initial one first: `dotnet ef migrations add InitialCreate --output-dir Data/Migrations`.
     

### 4. Build and Run the App
Build the project to compile and check for errors:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

- The app will start on `https://localhost:7xxx` (port shown in console output).
- Open your browser to the URL and navigate to `/Account/Register` to create an account, then `/Account/Login` for JWT auth.

For development in Visual Studio: Open the `.sln` file and press **F5** (debug) or **Ctrl+F5** (no debug).

### 5. Authentication Flow
- **Register**: POST to `/Account/Register` with email/password (validated via EF).
- **Login**: POST to `/Account/Login` returns a JWT token—store it in localStorage (handled in Blazor via JS interop if needed).
- **Protected Routes**: Use `[Authorize]` attributes on controllers for JWT validation.
- Token expiry and refresh can be extended in `Program.cs` JWT configuration.

## Project Structure
```
TodoListApp/
├── Controllers/          # MVC controllers for auth and todos
├── Data/                 # DbContext and migrations
│   ├── ApplicationDbContext.cs
│   └── Migrations/       # EF migration files
├── Models/               # Entity models (Todo, User) and ViewModels
├── Views/                # Razor views with Blazor components
│   ├── Shared/
│   └── Todos/            # Blazor-integrated todo views
├── wwwroot/              # Static files (CSS/JS)
├── Program.cs            # App configuration (services, JWT, EF)
├── appsettings.json      # Connection strings and settings
└── TodoListApp.csproj    # Project file
```

## Troubleshooting
- **Migration Errors**: Run `dotnet ef migrations list` to check status. Remove/re-add if needed: `dotnet ef migrations remove`.
- **Port Conflicts**: Edit `launchSettings.json` under `Properties`.
- **JWT Issues**: Verify `Microsoft.AspNetCore.Authentication.JwtBearer` is registered in `Program.cs`.
- **Blazor Not Rendering**: Ensure `<script src="_framework/blazor.server.js"></script>` is in `_Layout.cshtml` (for Server) or check WebAssembly setup.

## Contributing
Feel free to fork the repo, create a branch, and submit a pull request for improvements (e.g., adding API endpoints or advanced Blazor features). Issues and feedback welcome!

---

*Built with Muwafak Helal using ASP.NET Core.*
