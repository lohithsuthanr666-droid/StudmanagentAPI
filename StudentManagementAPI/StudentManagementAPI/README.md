# StudentManagementAPI

A simple REST API built with ASP.NET Core Web API (C#) to manage student records.
It supports full CRUD operations, input validation and Swagger documentation.
Data is stored in an in-memory list, so it resets when the app restarts.

## Features

- Get all students and get a student by ID
- Add, update and delete students
- Model validation with `[Required]`, `[StringLength]`, `[Range]` and `[EmailAddress]`
- Correct HTTP status codes (200, 201, 204, 400, 404)
- Swagger/OpenAPI interactive documentation

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- Swashbuckle (Swagger/OpenAPI)
- Git and GitHub

## Project Structure

```
StudentManagementAPI/
├── Controllers/
│   └── StudentsController.cs
├── Models/
│   └── Student.cs
├── Program.cs
├── StudentManagementAPI.csproj
├── appsettings.json
└── README.md
```

## Setup Instructions

1. Install the [.NET SDK](https://dotnet.microsoft.com/download) (version 10, or change `TargetFramework` in the `.csproj` to match your installed SDK).
2. Clone the repository:
   ```
   git clone https://github.com/YOUR-USERNAME/StudentManagementAPI.git
   cd StudentManagementAPI
   ```
3. Restore packages and run:
   ```
   dotnet restore
   dotnet run
   ```
4. Open the URL shown in the terminal (for example `http://localhost:5xxx`).
   You will be redirected to the Swagger page at `/swagger`.

## API Endpoints

| Method | Endpoint             | Description         | Success Code   |
|--------|----------------------|---------------------|----------------|
| GET    | `/api/students`      | Get all students    | 200 OK         |
| GET    | `/api/students/{id}` | Get a student by ID | 200 OK         |
| POST   | `/api/students`      | Add a new student   | 201 Created    |
| PUT    | `/api/students/{id}` | Update a student    | 204 No Content |
| DELETE | `/api/students/{id}` | Delete a student    | 204 No Content |

## Validation Rules

| Field  | Rule                          |
|--------|-------------------------------|
| Name   | Required, 2 to 100 characters |
| Email  | Required, valid email format  |
| Age    | Between 16 and 100            |
| Course | Required, max 50 characters   |

## Example Requests

**POST /api/students**
```json
{
  "name": "Rahul Sharma",
  "email": "rahul@example.com",
  "age": 20,
  "course": "Mechanical Engineering"
}
```

**PUT /api/students/1**
```json
{
  "name": "Arjun Kumar",
  "email": "arjun.kumar@example.com",
  "age": 19,
  "course": "Artificial Intelligence"
}
```

## Response Status Codes

| Code | Meaning                                |
|------|----------------------------------------|
| 200  | OK, request succeeded (GET)            |
| 201  | Created, student added (POST)          |
| 204  | No Content, update or delete succeeded |
| 400  | Bad Request, validation failed         |
| 404  | Not Found, student ID does not exist   |

## Notes

- Storage is an in-memory `List<Student>`. All data resets when the application restarts.
- No database or Entity Framework is used, to keep the project simple.

## Author

Your Name – Internship Task 03
