# 🎓 Training Center Management System

A backend Web API for managing a Training Center, built using **ASP.NET Core Web API** with a layered architecture.

The project demonstrates a clean separation of responsibilities using the **Repository Pattern**, **Service Layer**, **DTOs**, **Entity Framework Core**, **AutoMapper**, and **JWT Authentication**.

---

## 🏗️ Architecture

The project follows a layered architecture:

```text
                    Client
                      │
                      ▼
             ┌─────────────────┐
             │  TrainingCenter │
             │       API       │
             │   Controllers   │
             └────────┬────────┘
                      │
                      ▼
             ┌─────────────────┐
             │     Business    │
             │      Layer      │
             │    Services     │
             │      DTOs       │
             │     Mapping     │
             └────────┬────────┘
                      │
                      ▼
             ┌─────────────────┐
             │   Data Access   │
             │   Repositories  │
             │    EF Core      │
             │    DbContext    │
             └────────┬────────┘
                      │
                      ▼
                ┌───────────┐
                │ SQL Server │
                └───────────┘
```

### Layers

#### TrainingCenterAPI

Responsible for:

* Controllers
* HTTP Requests and Responses
* Authentication
* Authorization
* Swagger / OpenAPI
* HTTP Status Codes

#### TrainingCenterBusinessLayer

Responsible for:

* Business Logic
* Services
* DTOs
* AutoMapper
* Business Validation
* Authorization Rules

#### TrainingCenterDataAccess

Responsible for:

* Entity Framework Core
* DbContext
* Entities
* Repository Pattern
* Database Access
* SQL Server Communication

---

## 🛠️ Technologies

* C#
* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Repository Pattern
* Service Layer
* DTOs
* AutoMapper
* JWT Authentication
* Authorization
* Swagger / OpenAPI
* LINQ
* Async / Await

---

## 📚 Features

### 👨‍🎓 Student Management

* Get all students
* Get student by ID
* Add student
* Update student
* Delete student
* Student validation
* DTO-based requests and responses

### 📖 Course Management

* Get courses
* Get course by ID
* Add course
* Update course
* Delete course
* Course-related data management

### 📝 Enrollment Management

* Manage student enrollments
* Connect students with courses
* Track enrollment information

### 🔐 Authentication & Authorization

* JWT Authentication
* Authorization
* Protected endpoints
* Business-level authorization checks

### 🗄️ Database

* SQL Server
* Entity Framework Core
* DbContext
* Repository Pattern
* Async database operations

### 📄 API Documentation

The project includes **Swagger / OpenAPI** for testing and documenting API endpoints.

---

## 📦 Project Structure

```text
Training-Center-Project
│
├── Database
│   └── TrainingCenterDB.bak
│
├── TrainingCenterAPI
│   ├── Controllers
│   ├── Program.cs
│   ├── appsettings.json
│   └── TrainingCenterAPI.csproj
│
├── TrainingCenterBusinessLayer
│   ├── DTOs
│   ├── Mapping
│   ├── Services
│   └── TrainingCenterBusinessLayer.csproj
│
├── TrainingCenterDataAccess
│   ├── Data
│   ├── Entities
│   ├── Repositories
│   └── TrainingCenterDataAccess.csproj
│
├── .gitignore
├── README.md
└── Training-Center-Project.sln
```

---

## 🔄 Request Flow

A typical request follows this flow:

```text
HTTP Request
     ↓
Controller
     ↓
Service
     ↓
Repository
     ↓
EF Core / DbContext
     ↓
SQL Server
     ↓
Repository
     ↓
Service
     ↓
DTO
     ↓
Controller
     ↓
HTTP Response
```

This separation keeps each layer focused on its own responsibility.

---

## 🧩 Design Patterns

### Repository Pattern

Repositories are responsible for communicating with the database.

```text
IStudentRepository
        ↓
StudentRepository
        ↓
AppDbContext
        ↓
SQL Server
```

### Service Layer

Services contain the business logic and coordinate between the API and repositories.

```text
IStudentService
        ↓
StudentService
        ↓
IStudentRepository
```

### DTO Pattern

DTOs are used to control the data exchanged between the API and clients instead of exposing database entities directly.

```text
Client
  ↓
StudentDTO
  ↓
Service
  ↓
Student Entity
  ↓
Repository
```

### AutoMapper

AutoMapper is used to map between DTOs and Entities.

```text
DTO  ↔  Entity
```

---

## ⚡ Entity Framework Core

The project uses **Entity Framework Core** as the ORM for database access.

EF Core is responsible for:

* Database communication
* LINQ queries
* Entity tracking
* CRUD operations
* Relationships between entities
* Async database operations

---

## 🗃️ Database

The project uses **SQL Server**.

A database backup is included in:

```text
Database/TrainingCenterDB.bak
```

### Restore Database

To restore the database:

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Right-click `Databases`.
4. Select `Restore Database...`.
5. Select `Device`.
6. Choose `TrainingCenterDB.bak`.
7. Restore the database.
8. Update the application's connection string.

---

## ⚙️ Configuration

Update the connection string in:

```text
TrainingCenterAPI/appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TrainingCenterDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

> Do not commit passwords, API keys, JWT secrets, or other sensitive credentials to GitHub.

---

## ▶️ How to Run

### Prerequisites

Make sure you have:

* .NET 8 SDK
* SQL Server
* SQL Server Management Studio
* Visual Studio 2022 or later

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/Training-Center-Project.git
```

### 2. Open the Solution

Open:

```text
Training-Center-Project.sln
```

### 3. Restore NuGet Packages

```bash
dotnet restore
```

### 4. Restore the Database

Restore:

```text
Database/TrainingCenterDB.bak
```

using SQL Server Management Studio.

### 5. Configure the Connection String

Update:

```text
TrainingCenterAPI/appsettings.json
```

with your SQL Server instance.

### 6. Run the API

```bash
dotnet run --project TrainingCenterAPI
```

Or run the project using Visual Studio.

---

## 📖 Swagger / API Documentation

After running the application, open Swagger:

```text
https://localhost:7174/swagger
```

The port may be different depending on the local configuration.

Swagger can be used to test the API endpoints directly.

---

## 🔐 Authentication

The API uses **JWT Bearer Authentication**.

Protected endpoints require a valid JWT access token.

Example:

```text
Authorization: Bearer <your-token>
```

---

## 🎯 Learning Goals

This project was created to practice and demonstrate:

* ASP.NET Core Web API
* Layered Architecture
* Separation of Concerns
* Repository Pattern
* Service Layer
* Entity Framework Core
* SQL Server
* DTOs
* AutoMapper
* CRUD Operations
* Validation
* Authentication
* Authorization
* Swagger / OpenAPI
* Async Programming
* Pagination
* Database Relationships
* Scalable Backend Design

---

## 🚀 Future Improvements

Possible future improvements include:

* Global Exception Handling
* Advanced Filtering
* Sorting
* Improved Pagination
* Logging
* Caching
* Unit Testing
* Integration Testing
* Refresh Tokens
* Role-Based Authorization
* API Versioning

---

## 👨‍💻 Author

**Anas Omar**

Software Engineering Student
Backend Developer | C# | .NET | ASP.NET Core

---

## 📄 License

This project is for educational and portfolio purposes.
