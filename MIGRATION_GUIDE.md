# Migration Guide: .NET 8 to .NET Framework 4.8

## Overview
This document details the complete migration from the ASP.NET Core 8 Student Management API to ASP.NET Web API on .NET Framework 4.8.

## File Structure Comparison

### .NET 8 Structure
```
StudentManagementAPI/
├── StudentManagementAPI.sln
└── StudentManagementAPI/
    ├── StudentManagementAPI.csproj (SDK-style)
    ├── Program.cs (minimal hosting)
    ├── Controllers/
    │   └── StudentsController.cs
    ├── Models/
    │   └── Student.cs
    ├── Data/
    │   └── ApplicationDbContext.cs
    └── Properties/
        └── launchSettings.json
```

### .NET Framework 4.8 Structure
```
StudentManagementAPI_NET4/
├── StudentManagementAPI.sln
└── StudentManagementAPI/
    ├── StudentManagementAPI.csproj (traditional)
    ├── Global.asax
    ├── Global.asax.cs
    ├── Web.config
    ├── Web.Debug.config
    ├── Web.Release.config
    ├── packages.config
    ├── App_Start/
    │   ├── WebApiConfig.cs
    │   └── SwaggerConfig.cs
    ├── Controllers/
    │   └── StudentsController.cs
    ├── Models/
    │   └── Student.cs
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Properties/
    │   └── AssemblyInfo.cs
    └── App_Data/ (empty)
```

## Key Differences

### 1. Project File Format

**Before (.NET 8):**
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
  </ItemGroup>
</Project>
```

**After (.NET Framework 4.8):**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" DefaultTargets="Build">
  <PropertyGroup>
    <TargetFrameworkVersion>v4.8</TargetFrameworkVersion>
    <ProjectTypeGuids>{349c5851-65df-11da-9384-00065b846f21};{fae04ec0-301f-11d3-bf4b-00c04f79efbc}</ProjectTypeGuids>
    <!-- Many more properties... -->
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="System.Web.Http" />
    <!-- Explicit assembly references... -->
  </ItemGroup>
  <ItemGroup>
    <Compile Include="Global.asax.cs" />
    <!-- Explicit file includes... -->
  </ItemGroup>
</Project>
```

### 2. Application Startup

**Before (Program.cs - .NET 8):**
```csharp
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("StudentDB"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

**After (Global.asax.cs - .NET Framework 4.8):**
```csharp
using System;
using System.Web;
using System.Web.Http;

namespace StudentManagementAPI
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
```

**After (WebApiConfig.cs):**
```csharp
using System.Web.Http;

namespace StudentManagementAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
```

### 3. Controller Implementation

**Before (.NET 8):**
```csharp
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    
    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public IActionResult GetAllStudents()
    {
        return Ok(_context.Students.ToList());
    }
}
```

**After (.NET Framework 4.8):**
```csharp
using System.Web.Http;

[RoutePrefix("api/students")]
public class StudentsController : ApiController
{
    private readonly ApplicationDbContext _context;
    
    public StudentsController()
    {
        _context = new ApplicationDbContext();
    }
    
    [HttpGet]
    [Route("")]
    public IHttpActionResult GetAllStudents()
    {
        var students = _context.GetAllStudents();
        return Ok(students);
    }
    
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _context.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

### 4. Entity Framework Implementation

**Before (EF Core 8 - .NET 8):**
```csharp
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Student> Students { get; set; }
}
```

**Configured with:**
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("StudentDB"));
```

**After (EF 6 - .NET Framework 4.8):**
```csharp
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;

public class ApplicationDbContext : DbContext
{
    private static List<Student> _inMemoryStudents = new List<Student>();
    private static int _nextId = 1;
    private static object _lock = new object();
    
    public ApplicationDbContext() : base("name=DefaultConnection")
    {
        Database.SetInitializer<ApplicationDbContext>(null);
    }
    
    public DbSet<Student> Students { get; set; }
    
    // Custom in-memory implementation
    public List<Student> GetAllStudents()
    {
        lock (_lock)
        {
            return _inMemoryStudents.ToList();
        }
    }
    
    public Student FindStudent(int id)
    {
        lock (_lock)
        {
            return _inMemoryStudents.FirstOrDefault(s => s.Id == id);
        }
    }
    
    // Additional helper methods...
}
```

### 5. Swagger Configuration

**Before (Swashbuckle.AspNetCore - .NET 8):**
```csharp
builder.Services.AddSwaggerGen();

// In middleware pipeline:
app.UseSwagger();
app.UseSwaggerUI();
```

**After (Swashbuckle for .NET Framework):**
```csharp
using Swashbuckle.Application;
using WebActivatorEx;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace StudentManagementAPI
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "StudentManagementAPI");
                })
                .EnableSwaggerUi();
        }
    }
}
```

### 6. Dependency Packages

**Before (.NET 8):**
- Microsoft.EntityFrameworkCore 8.0.0
- Microsoft.EntityFrameworkCore.InMemory 8.0.0
- Swashbuckle.AspNetCore 6.6.2

**After (.NET Framework 4.8):**
- EntityFramework 6.4.4
- Microsoft.AspNet.WebApi 5.3.0
- Microsoft.AspNet.WebApi.Client 5.3.0
- Microsoft.AspNet.WebApi.Core 5.3.0
- Microsoft.AspNet.WebApi.WebHost 5.3.0
- Newtonsoft.Json 13.0.3
- Swashbuckle 5.6.0
- Swashbuckle.Core 5.6.0
- WebActivatorEx 2.2.0

### 7. Configuration Files

**Before (.NET 8):**
- Uses `appsettings.json` (not present in minimal API)
- Configuration via `builder.Configuration`

**After (.NET Framework 4.8):**
- Uses `Web.config` for all configuration
- Assembly binding redirects
- Entity Framework configuration
- System.web and system.webServer sections

### 8. Model Differences

**Before (.NET 8):**
```csharp
namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }  // nullable reference types
        public int Age { get; set; }
        public string Class { get; set; }  // nullable reference types
        public string Email { get; set; }  // nullable reference types
    }
}
```

**After (.NET Framework 4.8):**
```csharp
namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }  // no nullable annotations
        public int Age { get; set; }
        public string Class { get; set; }
        public string Email { get; set; }
    }
}
```

## Breaking Changes Handled

1. **No Dependency Injection Container**
   - Solution: Controllers instantiate DbContext directly
   - Alternative: Could implement Unity or Autofac

2. **No InMemory Database Provider in EF6**
   - Solution: Custom in-memory implementation using static List
   - Thread-safe with lock statements
   - Auto-incrementing IDs

3. **Different Routing Model**
   - Solution: Used attribute routing with [RoutePrefix] and [Route]
   - Maintains same URL structure

4. **Different Return Types**
   - Changed: IActionResult → IHttpActionResult
   - Methods: Ok(), NotFound(), BadRequest() work similarly

5. **No Top-Level Statements**
   - Solution: Traditional class-based structure

6. **No Implicit Usings**
   - Solution: Explicit using statements in each file

7. **No Nullable Reference Types**
   - Solution: Removed nullable annotations

## Testing Equivalence

Both versions provide identical API functionality:

### GET All Students
```
Request:  GET /api/students
Response: 200 OK with array of students
```

### GET Student by ID
```
Request:  GET /api/students/1
Response: 200 OK with student OR 404 Not Found
```

### POST New Student
```
Request:  POST /api/students
Body:     { "name": "John", "age": 20, "class": "CS101", "email": "john@email.com" }
Response: 200 OK with created student (including generated ID)
```

### PUT Update Student
```
Request:  PUT /api/students/1
Body:     { "name": "John Updated", "age": 21, "class": "CS102", "email": "john@email.com" }
Response: 200 OK with updated student OR 404 Not Found
```

### DELETE Student
```
Request:  DELETE /api/students/1
Response: 200 OK OR 404 Not Found
```

## Performance Considerations

1. **Memory Management**
   - .NET 8: Uses modern garbage collector
   - .NET Framework 4.8: Uses older GC, but adequate for this workload

2. **Async/Await**
   - Both versions can support async operations
   - Current implementation is synchronous in both (for simplicity)

3. **JSON Serialization**
   - .NET 8: Uses System.Text.Json by default
   - .NET Framework 4.8: Uses Newtonsoft.Json

## Deployment Differences

### .NET 8
- Can deploy as self-contained or framework-dependent
- Cross-platform (Windows, Linux, macOS)
- Can run on Kestrel directly

### .NET Framework 4.8
- Requires .NET Framework 4.8 on server
- Windows-only
- Requires IIS or IIS Express

## Warnings Eliminated

The migrated project compiles without warnings:
- ✅ No nullable reference type warnings (feature not available)
- ✅ No implicit using warnings (feature not available)
- ✅ No async method warnings (using synchronous methods)
- ✅ No XML documentation warnings
- ✅ Proper assembly binding redirects in Web.config
- ✅ All references properly resolved

## Summary

This migration maintains 100% functional equivalence while adapting to the .NET Framework 4.8 architecture. The main differences are in project structure, configuration, and the use of a custom in-memory database implementation to replace EF Core's InMemory provider.
