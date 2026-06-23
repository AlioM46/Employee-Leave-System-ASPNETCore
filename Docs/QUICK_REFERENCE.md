# Quick Reference Guide

## 🎯 TL;DR - What This Project Does

**Employee Leave Management System** with:
- Employees request leave ➜ Managers approve/reject ➜ System tracks everything
- Prevents double-booking (no overlapping leaves)
- Maintains audit trail of all changes
- Built with Clean Architecture (4 separate layers)

---

## 🏃 Quick Start

### Run the Project
```bash
cd C:\Users\aliom\OneDrive\Desktop\C#-Clean-Arch
dotnet build
dotnet run --project WebApi/WebApi.csproj
```

**Access API**: `http://localhost:5000`
**Database**: Auto-created at `app.db` (SQLite)

---

## 📚 Documentation Structure

| File | Purpose | Audience |
|------|---------|----------|
| **WORKFLOW.md** | Complete workflow explanation (THIS DOCUMENT) | Everyone |
| **DIAGRAMS.md** | Visual architecture & flow diagrams | Visual learners |
| **COVERAGE_PLAN.md** | Testing & implementation roadmap | Project managers |
| **This file** | Quick reference for developers | Developers |

---

## 🗺️ Project Structure at a Glance

```
C#-Clean-Arch/
├── Domain/                    ← Business entities (Employee, LeaveRequest, etc.)
├── Application/               ← Use cases (Services, DTOs, Validators)
├── Infrastructure/            ← Data access (Repositories, DbContext)
├── WebApi/                    ← HTTP layer (Controllers, Middleware)
├── WORKFLOW.md               ← 📖 Read first
├── DIAGRAMS.md               ← 📊 Visual reference
└── COVERAGE_PLAN.md          ← 🎯 Next steps
```

---

## 🔑 Key Concepts

### **What is Clean Architecture?**
Four independent layers where outer layers depend on inner, but inner NEVER depend on outer:
- **Domain** (innermost): Just C# classes, zero external dependencies
- **Application**: Business logic, no HTTP/database code
- **Infrastructure**: Database/external services, implements Application interfaces
- **WebApi** (outermost): HTTP only, calls Application layer

**Why?** Easy to test, modify, and understand.

---

### **How Data Flows**

```
User sends HTTP request
         ↓
WebApi Controller receives it
         ↓
Application Service validates & processes
         ↓
Infrastructure Repository saves to database
         ↓
Response returns to user
```

---

### **The Four Request Lifecycle Steps**

| Step | What Happens | File |
|------|--------------|------|
| 1. Receive | HTTP JSON → C# object | LeaveRequestsController.cs |
| 2. Validate | Check business rules | CreateLeaveRequestValidator.cs |
| 3. Process | Orchestrate operations | LeaveRequestService.cs |
| 4. Persist | Save to database | LeaveRequestRepository.cs |

---

## 🛣️ Common Paths Through Code

### **Path 1: User Creates Leave Request**
```
client (POST JSON)
    ↓
WebApi/Controllers/LeaveRequestsController.cs:Create()
    ↓
Application/Validators/CreateLeaveRequestValidator.cs
    ↓
Application/Services/LeaveRequestService.cs:CreateAsync()
    ↓
Infrastructure/Repositories/LeaveRequestRepository.cs:AddAsync()
    ↓
Infrastructure/Data/AppDbContext.cs:SaveChangesAsync()
    ↓
SQLite Database
```

### **Path 2: Manager Approves Leave**
```
client (POST approve)
    ↓
LeaveRequestsController.cs:Approve()
    ↓
LeaveRequestService.cs:ApproveAsync()
    ↓
LeaveRequestRepository.cs:Update() + AddHistoryAsync()
    ↓
AppDbContext.cs:SaveChangesAsync()
    ↓
SQLite Database
```

---

## 💻 API Endpoints Cheatsheet

| Method | Endpoint | Purpose | Input |
|--------|----------|---------|-------|
| **POST** | `/api/leave-requests` | Create leave | CreateLeaveRequestDto |
| **GET** | `/api/leave-requests` | List leaves | Query params |
| **PUT** | `/api/leave-requests/{id}` | Update leave | UpdateLeaveRequestDto |
| **DELETE** | `/api/leave-requests/{id}` | Delete leave | None |
| **POST** | `/api/leave-requests/{id}/approve` | Approve | ReviewLeaveRequestDto |
| **POST** | `/api/leave-requests/{id}/reject` | Reject | ReviewLeaveRequestDto |
| **POST** | `/api/leave-requests/{id}/cancel` | Cancel | None |

### Example Request
```bash
curl -X POST http://localhost:5000/api/leave-requests \
  -H "Content-Type: application/json" \
  -d '{
    "employeeId": 1,
    "startDate": "2024-01-15",
    "endDate": "2024-01-20",
    "reason": "Personal leave"
  }'
```

### Example Response
```json
{
  "id": 101,
  "employeeId": 1,
  "startDate": "2024-01-15T00:00:00",
  "endDate": "2024-01-20T00:00:00",
  "reason": "Personal leave",
  "status": "Pending",
  "createdAt": "2024-01-10T09:00:00Z",
  "reviewedAt": null
}
```

---

## 📊 Database Schema Quick View

```sql
EMPLOYEES (1 --- many) LEAVEREQUESTS (1 --- many) LEAVEACTIONHISTORIES

Employees:
  id, name, email, department, managerId (self-ref)

LeaveRequests:
  id, employeeId (FK), startDate, endDate, reason, 
  status (1=Pending, 2=Approved, 3=Rejected), 
  createdAt, reviewedAt

LeaveActionHistories:
  id, leaveRequestId (FK), action, comment, createdAt, createdBy
```

---

## 🐛 Where to Find Things

### **Need to add a new validation rule?**
→ File: `Application/Validators/CreateLeaveRequestValidator.cs`
→ Class: `CreateLeaveRequestValidator`
→ Add: `RuleFor(x => x.PropertyName).CustomRule...`

### **Need to add a new API endpoint?**
→ File: `WebApi/Controllers/LeaveRequestsController.cs`
→ Add: `[HttpGet("{id}")]` method
→ Call: `_service` method

### **Need to add a new service method?**
→ File: `Application/Services/LeaveRequestService.cs`
→ Add: `public async Task MethodName(...)`
→ Use: `_repository` for data access

### **Need to add database query?**
→ File: `Infrastructure/Repositories/LeaveRequestRepository.cs`
→ Add: `public async Task QueryMethod(...)`
→ Use: `_context` for database access

### **Need to change database structure?**
→ File: `Infrastructure/Data/AppDbContext.cs`
→ Add: DbSet property
→ Configure: In `OnModelCreating()` method
→ Create migration: `dotnet ef migrations add MigrationName`

---

## 🚀 Common Tasks

### **Add a New Property to LeaveRequest**

**Step 1**: Domain
```csharp
// Domain/Entities/LeaveRequest.cs
public string? ApprovalComment { get; set; }  // NEW
```

**Step 2**: DTO
```csharp
// Application/Dtos/LeaveRequestDtos.cs
public record LeaveRequestResponseDto(
    // ... existing fields
    string? ApprovalComment  // NEW
);
```

**Step 3**: Service (mapper)
```csharp
// Application/Services/LeaveRequestService.cs
private static LeaveRequestResponseDto MapToDto(LeaveRequest r) => new(
    r.Id, r.EmployeeId, /* ... */
    r.ApprovalComment  // NEW
);
```

**Step 4**: Database
```csharp
dotnet ef migrations add AddApprovalComment
dotnet ef database update
```

---

### **Add a New Endpoint**

**Step 1**: Add method to service
```csharp
// Application/Services/LeaveRequestService.cs
public async Task<int> GetTotalLeaveDaysAsync(int employeeId)
{
    var leaves = await _repository.GetAllAsync(employeeId, "Approved", null);
    return leaves.Sum(x => (x.EndDate - x.StartDate).Days);
}
```

**Step 2**: Add to controller
```csharp
// WebApi/Controllers/LeaveRequestsController.cs
[HttpGet("{employeeId}/total-days")]
public async Task<IActionResult> GetTotalLeaveDays(int employeeId)
{
    var total = await _service.GetTotalLeaveDaysAsync(employeeId);
    return Ok(new { employeeId, totalDays = total });
}
```

---

### **Write a Unit Test**

```csharp
// Tests/Application.Tests/Services/LeaveRequestServiceTests.cs
[Fact]
public async Task CreateAsync_WithValidData_CreatesLeaveRequest()
{
    // Arrange
    var mockRepo = new Mock<ILeaveRequestRepository>();
    mockRepo.Setup(r => r.HasOverlappingRequestAsync(
        It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
        .ReturnsAsync(false);
    
    var service = new LeaveRequestService(mockRepo.Object);
    var dto = new CreateLeaveRequestDto(1, new DateTime(2024, 1, 15), 
        new DateTime(2024, 1, 20), "Personal");
    
    // Act
    var result = await service.CreateAsync(dto);
    
    // Assert
    Assert.NotNull(result);
    Assert.Equal(1, result.EmployeeId);
    mockRepo.Verify(r => r.AddAsync(It.IsAny<LeaveRequest>()), Times.Once);
}
```

---

## ⚙️ Configuration

### **Database Connection**
```csharp
// WebApi/Program.cs
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite("Data Source=app.db")  // ← Change here
);
```

### **Validation Messages**
```csharp
// Application/Validators/CreateLeaveRequestValidator.cs
RuleFor(x => x.EmployeeId)
    .GreaterThan(0)
    .WithMessage("معرف الموظف غير صحيح.");  // ← Error message
```

### **Logging Level**
```json
// WebApi/appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## 🔍 Debugging Tips

### **Can't create leave request?**
1. Check: `CreateLeaveRequestValidator` rules passed?
2. Check: Is there overlapping leave already?
3. Check: Does employee exist in database?
4. Check: Database has write permissions?

### **Endpoint returns 500 error?**
1. Check: Exception in `ExceptionHandlingMiddleware`
2. Check: Database connection string correct?
3. Check: All migrations applied? (`dotnet ef database update`)
4. Check: Dependency injection registered? (in `Program.cs`)

### **Data not saving to database?**
1. Check: `SaveChangesAsync()` called?
2. Check: Transaction committed?
3. Check: No validation errors?
4. Check: Foreign keys valid?

### **Tests failing?**
1. Check: Mock setup correct?
2. Check: Test data valid?
3. Check: Expected behavior correct?
4. Check: Async/await used properly?

---

## 📖 Design Patterns Used

| Pattern | Where | Why |
|---------|-------|-----|
| **Dependency Injection** | Program.cs | Loose coupling |
| **Repository** | LeaveRequestRepository | Abstract data access |
| **Service** | LeaveRequestService | Centralize business logic |
| **DTO** | Dtos folder | Decouple API contracts |
| **Validator** | Validators folder | Reusable validation |
| **Middleware** | ExceptionHandlingMiddleware | Cross-cutting concerns |

---

## 🎓 Learning Order

1. **First**: Read WORKFLOW.md (understand WHAT)
2. **Second**: Review DIAGRAMS.md (understand HOW)
3. **Third**: Look at existing code in this order:
   - Domain/Entities/LeaveRequest.cs (the core)
   - Application/Services/LeaveRequestService.cs (the logic)
   - Infrastructure/Repositories/LeaveRequestRepository.cs (the queries)
   - WebApi/Controllers/LeaveRequestsController.cs (the endpoints)
4. **Fourth**: Write a unit test (practice understanding)
5. **Fifth**: Add a new feature (apply learning)

---

## 🚨 Don't Do This

❌ **Don't** put database code in controller
❌ **Don't** ignore validation errors
❌ **Don't** expose domain entities directly in API
❌ **Don't** forget to register in DI container
❌ **Don't** mix concerns across layers
❌ **Don't** hardcode connection strings
❌ **Don't** skip error handling
❌ **Don't** ignore null reference exceptions

✅ **Do** follow the layer separation
✅ **Do** use interfaces for abstraction
✅ **Do** return DTOs from APIs
✅ **Do** register all services in Program.cs
✅ **Do** handle exceptions properly
✅ **Do** use configuration for secrets
✅ **Do** write tests for business logic
✅ **Do** use async/await for I/O

---

## 📞 Quick Answers

### **Q: How do I add a new leave status?**
A: Edit `Domain/Enums/LeaveStatus.cs`, add enum value, update service logic

### **Q: How do I prevent a specific user from approving?**
A: Add authorization check in `LeaveRequestsController.Approve()` method

### **Q: How do I cache employee data?**
A: Wrap `IEmployeeRepository` with caching layer in `Program.cs`

### **Q: How do I send email on approval?**
A: Add `IEmailService` to DI, call in `LeaveRequestService.ApproveAsync()`

### **Q: How do I add pagination?**
A: Add `pageNumber`, `pageSize` parameters to `GetAllAsync()` in service

### **Q: How do I change database to SQL Server?**
A: Change connection string and DbContext configuration in `Program.cs`

### **Q: How do I add an admin panel?**
A: Create new `AdminController`, add authorization, use existing services

### **Q: How do I export to Excel?**
A: Add EPPlus NuGet package, create export method in service, call from controller

---

## 🔗 File Cross-Reference

| Concept | Domain | Application | Infrastructure | WebApi |
|---------|--------|-------------|-----------------|--------|
| **Leave Request** | LeaveRequest.cs | Dtos/LeaveRequestDtos.cs | LeaveRequestRepository.cs | LeaveRequestsController.cs |
| **Employee** | Employee.cs | Dtos/EmployeeDtos.cs | (future) | (future) |
| **Validation** | — | CreateLeaveRequestValidator.cs | — | Auto-registered |
| **Service** | — | Services/LeaveRequestService.cs | — | Injected |
| **Repository** | — | Interfaces/ILeaveRequestRepository.cs | Repositories/LeaveRequestRepository.cs | Injected |
| **Database** | — | — | Data/AppDbContext.cs | Program.cs config |
| **Error Handling** | — | — | — | Middlewares/ExceptionHandlingMiddleware.cs |
| **Dependency Injection** | — | — | — | Program.cs |

---

## 📊 Stats

| Metric | Count |
|--------|-------|
| Database tables | 3 (Employees, LeaveRequests, LeaveActionHistories) |
| API endpoints | 7 |
| Service methods | 7 |
| Validators | 1 |
| DTOs | 4 |
| Entities | 3 |
| Enums | 1 |
| Controllers | 1 |
| Middlewares | 1 |

---

## 🎯 Next Steps

1. **Read WORKFLOW.md** - Understand the complete flow
2. **Study DIAGRAMS.md** - See visual representations
3. **Review COVERAGE_PLAN.md** - See what to build next
4. **Run existing code** - Get it working
5. **Write tests** - Ensure quality (Phase 2)
6. **Add features** - Extend functionality (Phase 3)

---

## 📝 Code Style Guide

**Naming**:
- Classes: `PascalCase` (LeaveRequest)
- Methods: `PascalCase` (CreateAsync)
- Properties: `PascalCase` (EmployeeId)
- Parameters: `camelCase` (employeeId)
- Private fields: `_camelCase` (_repository)

**Formatting**:
- 4 spaces indentation
- Braces on same line (C# style)
- One statement per line
- Comments for WHY not WHAT

**Async**:
- All I/O operations async
- Use `async Task` for no return value
- Use `async Task<T>` for return value
- Always `await` async calls

---

**Last Updated**: 2024 | **Project**: Employee Leave Management System | **Architecture**: Clean Architecture

