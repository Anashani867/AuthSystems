# User Authentication and Authorization System

## Project Overview
This project is a simple user authentication and authorization system built with **.NET 7** and **MySQL**.  
It allows users to register, log in, and access protected routes based on roles (`User` and `Admin`) using **JWT authentication**.

---

## Prerequisites
- [.NET 7 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/7.0)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)
- An IDE (e.g., Visual Studio, VS Code)
- Postman or Swagger for testing APIs

---

## Setup Instructions

1. **Clone the repository**
```bash
git clone <your-repository-url>
cd <your-project-folder>

2.
Configure database connection
Update the appsettings.json file with your MySQL credentials:


"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=auth_system;user=root;password=your_password;"
}


3.Apply database migrations

dotnet ef migrations add InitialCreate
dotnet ef database update

This will create the Users, Roles, and Permissions tables and seed the default roles.

4.Run the application
dotnet run

The application will start on http://localhost:5000 by default.

5.Test the APIs
Use Postman or Swagger to test the following endpoints:
- POST /api/auth/register : Register a new user
- POST /api/auth/login : Log in and receive a JWT token
- GET /api/protected/user : Access protected route for Users
- GET /api/protected/admin : Access protected route for Admins
Make sure to include the JWT token in the Authorization header for protected routes.
---
## Project Structure
- Controllers/: Contains API controllers for authentication and protected routes.
- Models/: Contains data models for Users, Roles, and Permissions.
- Services/: Contains business logic for authentication and authorization.
- Data/: Contains database context and migration files.
- appsettings.json: Configuration file for database connection and JWT settings.
---	
✅ After doing this:

Save the file.

Make sure appsettings.json contains the correct database password.

Run the project using dotnet run.

Open Swagger or Postman and test all the endpoints as shown in the README.
