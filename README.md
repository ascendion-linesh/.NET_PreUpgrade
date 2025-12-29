# Student Management API - .NET Framework 4.8

This is a downgraded version of the original .NET 8 Student Management API, now running on .NET Framework 4.8.

## Changes Made

### Framework Changes
- **Target Framework**: Changed from .NET 8 to .NET Framework 4.8
- **Project Type**: Changed from ASP.NET Core to ASP.NET Web API
- **Project File Format**: Changed from SDK-style to traditional .csproj format

### Architecture Changes
- **Startup**: Replaced minimal hosting model with Global.asax and Application_Start
- **Configuration**: Changed from Program.cs to WebApiConfig.cs
- **Dependency Injection**: Removed built-in DI container (controllers create DbContext directly)

### Package Changes
- **Entity Framework**: Changed from EF Core 8.0 to Entity Framework 6.4.4
- **In-Memory Database**: Implemented custom in-memory storage (EF6 doesn't have InMemory provider)
- **Swagger**: Changed from Swashbuckle.AspNetCore to Swashbuckle 5.6.0 for .NET Framework
- **Web API**: Using Microsoft.AspNet.WebApi 5.3.0

### Code Changes
- **Nullable Reference Types**: Removed (not available in .NET Framework 4.8)
- **Implicit Usings**: Removed (not available in .NET Framework 4.8)
- **Top-level Statements**: Replaced with traditional class-based structure
- **Controller Base**: Changed from ControllerBase to ApiController
- **Return Types**: Changed from IActionResult to IHttpActionResult
- **Routing**: Changed to attribute routing with [RoutePrefix] and [Route]

### In-Memory Database Implementation
Since Entity Framework 6 doesn't have a native in-memory provider, the ApplicationDbContext now uses:
- Static in-memory List<Student> for data storage
- Thread-safe operations with lock statements
- Helper methods for CRUD operations
- Auto-incrementing ID generation

## Building the Project

### Prerequisites
- Visual Studio 2019 or later (with .NET Framework 4.8 SDK)
- OR MSBuild Tools with .NET Framework 4.8 targeting pack

### Using Visual Studio
1. Open `StudentManagementAPI.sln` in Visual Studio
2. Restore NuGet packages (right-click solution → Restore NuGet Packages)
3. Build the solution (Ctrl+Shift+B)
4. Run the project (F5)

### Using MSBuild (Command Line)
```bash
# Restore NuGet packages
nuget restore StudentManagementAPI.sln

# Build the solution
msbuild StudentManagementAPI.sln /p:Configuration=Release
```

## Running the Application

### Using IIS Express (Recommended)
1. Open the project in Visual Studio
2. Press F5 to run with debugging (or Ctrl+F5 without debugging)
3. The application will start at `https://localhost:44300/`
4. Swagger UI will be available at `https://localhost:44300/swagger/`

### Using IIS
1. Build the project
2. Copy the contents of `bin` folder to IIS application folder
3. Configure IIS application pool to use .NET Framework 4.8
4. Set the application URL in IIS

## API Endpoints

All endpoints work exactly the same as the .NET 8 version:

- **GET** `/api/students` - Get all students
- **GET** `/api/students/{id}` - Get student by ID
- **POST** `/api/students` - Add a new student
- **PUT** `/api/students/{id}` - Update student by ID
- **DELETE** `/api/students/{id}` - Delete student by ID

## Testing with Swagger

Navigate to `https://localhost:44300/swagger/` to access the Swagger UI where you can:
- View all API endpoints
- Test API operations interactively
- See request/response schemas

## Functional Equivalence

This .NET Framework 4.8 version maintains 100% functional equivalence with the original .NET 8 version:

✅ All CRUD operations work identically
✅ In-memory data storage (session-based)
✅ Swagger/OpenAPI documentation
✅ JSON serialization/deserialization
✅ HTTP status codes and responses
✅ Route structure and naming

## Notes

- The in-memory database is session-based and will reset when the application restarts
- Data is shared across all requests within the same application instance
- Thread-safe operations ensure data consistency in concurrent scenarios
- No actual database connection is required

## Troubleshooting

### Build Errors
- Ensure .NET Framework 4.8 SDK is installed
- Restore NuGet packages before building
- Check that all references are properly resolved

### Runtime Errors
- Verify IIS Express or IIS is configured for .NET Framework 4.8
- Check that all NuGet packages are restored in the bin folder
- Ensure the application pool identity has appropriate permissions

### Port Conflicts
If port 44300 is in use, you can change it in:
- `StudentManagementAPI.csproj` (IISExpressSSLPort property)
- Visual Studio: Project Properties → Web → Project Url
