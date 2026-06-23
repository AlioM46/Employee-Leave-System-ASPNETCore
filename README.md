# Employee Leave Management System
An ASP.NET Core 10 Web API built using **Clean Architecture**, EF Core, and SQLite to manage employee leave requests.
## 🏗️ Structure
* **Domain**: Entities and business rules.
* **Application**: DTOs, interfaces, and leave logic.
* **Infrastructure**: EF Core mappings, SQLite DbContext, and repositories.
* **Api**: Controllers, validation pipelines, and Swagger UI.
---
## 🚀 Key Features
* Create, update, cancel, and delete leave requests.
* Prevent overlapping requests.
* Manager approvals, rejections, and subordinate tracking.
* Query filtering, pagination, and sorting.
* FluentValidation pipeline.
---
## 🏁 Getting Started
### 1. Setup the Database
Apply Entity Framework migrations:
```bash
dotnet ef database update --project Infrastructure --startup-project Api
2. Run the Application
bash
dotnet run --project Api
3. Open Swagger UI (API Docs)
Navigate to:
```


## ⚙️ Running the Project
```bash
# Navigate to the Api project
cd Api

# Run the application
dotnet run

# Open Swagger UI (API Docs)
http://localhost:5087/swagger
```