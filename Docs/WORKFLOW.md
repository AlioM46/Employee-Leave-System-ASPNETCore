# Employee Leave Management System - Complete Workflow Documentation

## 📋 Project Overview

**What**: An Enterprise-level Employee Leave Management System built with Clean Architecture principles in C# .NET 8

**Why**: To manage employee leave requests with approval workflows, prevent overlapping leave dates, track action history, and maintain separation of concerns across layers

**Architecture Pattern**: Clean Architecture (4-layer structure)

---

## 🏗️ Architecture Layers Explained

### Layer 1: **Domain Layer** (Core Business Logic)
**Location**: `/Domain`

**What it contains**:
- **Entities**: Pure C# classes representing real-world objects
  - `Employee`: Represents a company employee
  - `LeaveRequest`: Represents a leave request submitted by an employee
  - `LeaveActionHistory`: Audit trail of all actions taken on leave requests

- **Enums**: `LeaveStatus` (Pending, Approved, Rejected)

**Why this layer exists**:
- Contains NO external dependencies (no database, no frameworks)
- Represents the core business rules
- Pure C# that can be reused anywhere
- Easy to unit test

**When it's used**:
- Referenced by ALL other layers
- It's the source of truth for business entities

**Example**: The `LeaveRequest` class defines:
```csharp
- Id (unique identifier)
- EmployeeId (which employee owns this request)
- StartDate & EndDate (leave period)
- Status (what state is it in?)
- CreatedAt (audit trail)
- Relationships to Employee and History records
```

---

### Layer 2: **Application Layer** (Use Cases & Business Logic)
**Location**: `/Application`

**What it contains**:

#### **DTOs (Data Transfer Objects)**
- `CreateLeaveRequestDto`: Data contract for creating a new leave request
- `UpdateLeaveRequestDto`: Data contract for modifying a leave request
- `ReviewLeaveRequestDto`: Data contract for approving/rejecting
- `LeaveRequestResponseDto`: Data contract for API responses
- `EmployeeResponseDto`: Data contract for employee responses

**Why DTOs**:
- Separate API contracts from internal entities
- Prevent exposing sensitive data
- Decouple from database structure
- Enable version management

#### **Validators**
- `CreateLeaveRequestValidator`: Uses FluentValidation to ensure:
  - Employee ID is valid (> 0)
  - Start date is not empty
  - End date is not empty
  - End date >= Start date

**Why validation here**:
- Business rules are enforced before database
- Consistent validation across all entry points
- Clear error messages (in Arabic for this project)
- Reusable across API, CLI, etc.

#### **Interfaces (Abstractions)**
- `IEmployeeRepository`: Defines how to access employee data
- `ILeaveRequestRepository`: Defines how to access leave request data

**Why interfaces**:
- Loose coupling between layers
- Easy to swap implementations (real DB vs mock for testing)
- Follows Dependency Inversion Principle

#### **Services**
- `LeaveRequestService`: Orchestrates leave request operations
  - `CreateAsync()`: Create new leave request
  - `UpdateAsync()`: Modify existing request
  - `DeleteAsync()`: Remove request
  - `ApproveAsync()`: Manager approves request
  - `RejectAsync()`: Manager rejects request
  - `GetAllAsync()`: Retrieve requests with filters

**What happens in Service**:
1. Validates incoming data
2. Checks business rules (overlapping dates, status constraints)
3. Orchestrates repository operations
4. Creates audit history
5. Returns result to presentation layer

**When this layer is used**:
- Every API request flows through here
- All business logic happens here
- Exception handling starts here

---

### Layer 3: **Infrastructure Layer** (Data Access)
**Location**: `/Infrastructure`

**What it contains**:

#### **Data Context (DbContext)**
- `AppDbContext`: Entity Framework Core configuration
  - Maps C# classes to database tables
  - Defines relationships between entities
  - Handles database connections

#### **Repository Implementations**
- `LeaveRequestRepository`: Implements `ILeaveRequestRepository`
  - `GetByIdAsync()`: Fetch single request
  - `GetAllAsync()`: Fetch with filtering (by employee, status, manager)
  - `AddAsync()`: Insert new request
  - `HasOverlappingRequestAsync()`: Check for date conflicts
  - `SaveChangesAsync()`: Persist changes

**Why Repository Pattern**:
- Abstracts database queries
- Easy to change database (SQL Server → PostgreSQL → MongoDB)
- Testable with mock repositories
- Centralized query logic

**When database operations occur**:
- When service calls repository methods
- All LINQ queries execute here
- SaveChanges() is where data hits the database

---

### Layer 4: **WebApi Layer** (Presentation)
**Location**: `/WebApi`

**What it contains**:

#### **Controllers**
- `LeaveRequestsController`: HTTP endpoints for leave management
  - `GET /api/leave-requests`: List requests with filters
  - `POST /api/leave-requests`: Create new request
  - `PUT /api/leave-requests/{id}`: Update request
  - `DELETE /api/leave-requests/{id}`: Delete request
  - `POST /api/leave-requests/{id}/approve`: Approve request
  - `POST /api/leave-requests/{id}/reject`: Reject request
  - `POST /api/leave-requests/{id}/cancel`: Cancel request

**Why API Controller**:
- Converts HTTP requests to C# objects
- Returns HTTP responses
- Handles routing

#### **Middlewares**
- `ExceptionHandlingMiddleware`: Catches ALL exceptions
  - Returns appropriate HTTP status codes
  - Formats error responses
  - Prevents sensitive error leaks

**Why Middleware**:
- Centralized error handling
- Consistent error format for all endpoints
- Catches exceptions from any layer

#### **Configuration (Program.cs)**
- Dependency Injection Setup:
  - Registers `AppDbContext` with SQLite
  - Registers `LeaveRequestRepository` as implementation of `ILeaveRequestRepository`
  - Registers `LeaveRequestService`
  - Configures FluentValidation

**Why DI Container**:
- Automatic object creation
- Manages object lifecycles
- Easy to swap implementations

**Settings Files**:
- `appsettings.json`: Production configuration
- `appsettings.Development.json`: Development overrides
- Database connection string, logging levels, etc.

---

## 🔄 Complete Data Flow Workflow

### **Use Case 1: Employee Creates Leave Request**

```
STEP 1: Client sends HTTP POST request
┌─────────────────────────────────────────────────┐
│ POST /api/leave-requests                        │
│ Body: {                                         │
│   "employeeId": 1,                              │
│   "startDate": "2024-01-15",                    │
│   "endDate": "2024-01-20",                      │
│   "reason": "Personal leave"                    │
│ }                                               │
└─────────────────────────────────────────────────┘
        ↓
STEP 2: WebApi receives and deserializes
┌─────────────────────────────────────────────────┐
│ LeaveRequestsController.Create()                │
│ - Receives CreateLeaveRequestDto                │
│ - Calls _service.CreateAsync(dto)               │
└─────────────────────────────────────────────────┘
        ↓
STEP 3: Validation Layer
┌─────────────────────────────────────────────────┐
│ CreateLeaveRequestValidator                     │
│ - EmployeeId > 0? ✓                             │
│ - StartDate not empty? ✓                        │
│ - EndDate not empty? ✓                          │
│ - EndDate >= StartDate? ✓                       │
│ If ANY validation fails → Throw exception       │
└─────────────────────────────────────────────────┘
        ↓
STEP 4: Business Logic Layer
┌─────────────────────────────────────────────────┐
│ LeaveRequestService.CreateAsync()               │
│ - Check overlapping dates in database           │
│   (query: existing requests for same employee   │
│    with overlapping dates and not rejected)     │
│ - If overlapping found → Throw exception        │
│ - Create new LeaveRequest entity:               │
│   • EmployeeId = 1                              │
│   • StartDate = 2024-01-15                      │
│   • EndDate = 2024-01-20                        │
│   • Status = Pending (default)                  │
│   • CreatedAt = DateTime.UtcNow                 │
└─────────────────────────────────────────────────┘
        ↓
STEP 5: Data Access Layer
┌─────────────────────────────────────────────────┐
│ LeaveRequestRepository.AddAsync()                │
│ - Create LeaveRequest record in database        │
│                                                 │
│ LeaveRequestRepository.AddHistoryAsync()         │
│ - Create LeaveActionHistory record:             │
│   • Action = "Created"                          │
│   • Comment = "تم إنشاء الطلب"                  │
│   • CreatedAt = DateTime.UtcNow                 │
│   • CreatedBy = "System"                        │
│                                                 │
│ LeaveRequestRepository.SaveChangesAsync()        │
│ - All changes COMMITTED to database             │
└─────────────────────────────────────────────────┘
        ↓
STEP 6: Response back through layers
┌─────────────────────────────────────────────────┐
│ Service returns: LeaveRequestResponseDto        │
│ Controller returns: HTTP 201 Created            │
│ Response body contains created request details  │
└─────────────────────────────────────────────────┘
        ↓
STEP 7: Client receives response
┌─────────────────────────────────────────────────┐
│ HTTP 201 Created                                │
│ Location: /api/leave-requests?employeeId=1    │
│ Body: {                                         │
│   "id": 101,                                    │
│   "employeeId": 1,                              │
│   "startDate": "2024-01-15",                    │
│   "endDate": "2024-01-20",                      │
│   "reason": "Personal leave",                   │
│   "status": "Pending",                          │
│   "createdAt": "2024-01-10T10:30:00Z",         │
│   "reviewedAt": null                            │
│ }                                               │
└─────────────────────────────────────────────────┘
```

**Timeline**: Happens in milliseconds, synchronously

**Why each step**:
1. **Serialization**: Convert JSON to C# objects
2. **Validation**: Catch errors early before database
3. **Business Logic**: Enforce rules (no overlapping)
4. **Database**: Persist to durable storage
5. **History**: Audit trail for compliance
6. **Response**: Inform client of success/failure

---

### **Use Case 2: Manager Approves Leave Request**

```
STEP 1: Manager sends approval
┌─────────────────────────────────────────────────┐
│ POST /api/leave-requests/101/approve            │
│ Body: {                                         │
│   "comment": "Approved - Coverage arranged"     │
│ }                                               │
└─────────────────────────────────────────────────┘
        ↓
STEP 2: Controller routes to service
┌─────────────────────────────────────────────────┐
│ LeaveRequestsController.Approve(101, dto)       │
│ Calls: _service.ApproveAsync(101, dto)          │
└─────────────────────────────────────────────────┘
        ↓
STEP 3: Fetch request from database
┌─────────────────────────────────────────────────┐
│ LeaveRequestRepository.GetByIdAsync(101)        │
│ - Database query: SELECT * FROM LeaveRequests   │
│   WHERE Id = 101                                │
│ - Returns LeaveRequest entity                   │
│ - If not found → Throw KeyNotFoundException      │
└─────────────────────────────────────────────────┘
        ↓
STEP 4: Update status
┌─────────────────────────────────────────────────┐
│ LeaveRequest.Status = LeaveStatus.Approved      │
│ LeaveRequest.ReviewedAt = DateTime.UtcNow       │
│ - Mark when decision was made                   │
└─────────────────────────────────────────────────┘
        ↓
STEP 5: Update repository
┌─────────────────────────────────────────────────┐
│ LeaveRequestRepository.Update(leaveRequest)     │
│ - Mark object for update (not persisted yet)    │
│                                                 │
│ LeaveRequestRepository.AddHistoryAsync(...)     │
│ - Create audit record:                          │
│   • Action = "Approved"                         │
│   • Comment = "Approved - Coverage arranged"    │
│   • CreatedAt = DateTime.UtcNow                 │
│   • CreatedBy = "Manager123" (from context)     │
│                                                 │
│ LeaveRequestRepository.SaveChangesAsync()        │
│ - COMMIT all changes to database                │
└─────────────────────────────────────────────────┘
        ↓
STEP 6: Return to client
┌─────────────────────────────────────────────────┐
│ HTTP 204 No Content                             │
│ (Success response with no body)                 │
└─────────────────────────────────────────────────┘
```

**Key Business Rules Enforced**:
- Cannot approve already-rejected requests
- Cannot approve already-cancelled requests
- Timestamp recorded for audit trail

---

### **Use Case 3: Employee Updates Leave Request**

```
STEP 1: Employee modifies request
┌─────────────────────────────────────────────────┐
│ PUT /api/leave-requests/101                     │
│ Body: {                                         │
│   "startDate": "2024-01-16",  (extended)        │
│   "endDate": "2024-01-22",    (extended)        │
│   "reason": "Personal leave - extended"         │
│ }                                               │
└─────────────────────────────────────────────────┘
        ↓
STEP 2: Fetch current request
┌─────────────────────────────────────────────────┐
│ Get request #101 from database                  │
│ Status = Pending (current)                      │
└─────────────────────────────────────────────────┘
        ↓
STEP 3: Business rule check
┌─────────────────────────────────────────────────┐
│ IF Status == Approved                           │
│   → Throw exception: "Cannot modify approved"   │
│                                                 │
│ Check new dates for overlaps:                   │
│ - Query overlapping requests for same employee  │
│ - EXCLUDE the current request (id = 101)        │
│ - If found → Throw: "New dates overlap"         │
└─────────────────────────────────────────────────┘
        ↓
STEP 4: Update entity properties
┌─────────────────────────────────────────────────┐
│ leaveRequest.StartDate = new value              │
│ leaveRequest.EndDate = new value                │
│ leaveRequest.Reason = new value                 │
│ leaveRequest.Status = Pending  (reset to check) │
│ - Reason: Allow manager to review updated info │
└─────────────────────────────────────────────────┘
        ↓
STEP 5: Persist changes
┌─────────────────────────────────────────────────┐
│ Repository.Update(leaveRequest)                 │
│ Repository.AddHistoryAsync(...)                 │
│   • Action = "Updated"                          │
│   • CreatedAt = DateTime.UtcNow                 │
│ Repository.SaveChangesAsync()                   │
│ - DATABASE UPDATED                              │
└─────────────────────────────────────────────────┘
        ↓
STEP 6: Response
┌─────────────────────────────────────────────────┐
│ HTTP 204 No Content                             │
└─────────────────────────────────────────────────┘
```

---

## 📊 Database Schema & Relationships

### **Employees Table**
```
Id (int, PrimaryKey)
Name (string)
Email (string)
Department (string)
ManagerId (int?, Foreign Key → Employees.Id)
```

**Relationships**:
- Employee can have ONE Manager (another Employee)
- Employee can have MANY Subordinates (other Employees)
- Employee can have MANY LeaveRequests

---

### **LeaveRequests Table**
```
Id (int, PrimaryKey)
EmployeeId (int, Foreign Key → Employees.Id)
StartDate (DateTime)
EndDate (DateTime)
Reason (string?)
Status (int) → maps to LeaveStatus enum (1=Pending, 2=Approved, 3=Rejected)
CreatedAt (DateTime) → default: DateTime.UtcNow
ReviewedAt (DateTime?) → null until manager reviews
```

**Relationships**:
- LeaveRequest belongs to ONE Employee
- LeaveRequest can have MANY LeaveActionHistories

**Constraints**:
- EndDate must be >= StartDate (validated in application layer)
- No overlapping requests for same employee (checked before insert)

---

### **LeaveActionHistories Table**
```
Id (int, PrimaryKey)
LeaveRequestId (int, Foreign Key → LeaveRequests.Id)
Action (string) → e.g., "Created", "Updated", "Approved", "Rejected"
Comment (string?)
CreatedAt (DateTime) → default: DateTime.UtcNow
CreatedBy (string) → e.g., "System", "Manager123"
```

**Purpose**: Audit trail - track every action for compliance/debugging

---

## 🔐 Dependency Injection & Configuration (Program.cs)

```csharp
// Step 1: Create WebApplication builder
var builder = WebApplication.CreateBuilder(args);

// Step 2: Add database context
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite("Data Source=app.db")
);
// WHY: Registers AppDbContext with connection string
// WHEN: At application startup, before any request

// Step 3: Add controllers with validation
builder.Services.AddControllers()
    .AddFluentValidation(fv => 
        fv.RegisterValidatorsFromAssemblyContaining<CreateLeaveRequestValidator>()
    );
// WHY: Auto-discovers and registers all validators
// WHEN: During controller registration

// Step 4: Register Repository
builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
// WHY: Each HTTP request gets new repository instance
// WHEN: When a request arrives

// Step 5: Register Service
builder.Services.AddScoped<LeaveRequestService>();
// WHY: Each request gets new service instance
// WHEN: When a request arrives

// Step 6: Build app
var app = builder.Build();

// Step 7: Add middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();
// WHY: Catches exceptions from any layer
// WHEN: BEFORE MapControllers - wraps all requests

// Step 8: Map routes
app.MapControllers();
// WHY: Scans for [ApiController] and [Route] attributes
// WHEN: During startup

// Step 9: Start listening
app.Run();
// WHY: Blocks thread, listens for HTTP requests
// WHEN: All configuration complete
```

**Scoped Lifecycle Explanation**:
- **Scoped** = one instance per HTTP request
- Ensures fresh state for each request
- Prevents data leakage between requests
- Disposed after response sent

---

## 🛡️ Exception Handling Flow

```
ANY exception thrown in request processing
        ↓
ExceptionHandlingMiddleware catches it
        ↓
IF InvalidOperationException
    ├─ HTTP 400 Bad Request
    └─ Example: "Cannot approve already-approved request"
        ↓
IF KeyNotFoundException
    ├─ HTTP 500 Internal Server Error
    └─ Example: "Leave request not found"
        ↓
IF Other Exception
    ├─ HTTP 500 Internal Server Error
    └─ Generic error message (hides internal details)
        ↓
Response body:
{
    "message": "Error message here"
}
```

---

## 🔍 Validation Rules Explained

### **CreateLeaveRequestValidator**

| Rule | What It Checks | Why | When Fails |
|------|--------|-----|-----------|
| EmployeeId > 0 | Must be positive integer | Ensures valid employee reference | HTTP 400 with message |
| StartDate NotEmpty | Cannot be null/default | Leave must have start date | HTTP 400 |
| EndDate NotEmpty | Cannot be null/default | Leave must have end date | HTTP 400 |
| EndDate >= StartDate | End not before start | Logical date range | HTTP 400 |

### **Business Logic Validation (Service)**

| Rule | What It Checks | Why | When Fails |
|------|--------|-----|-----------|
| No overlapping dates | Check existing leave during same period | Cannot take 2 overlapping leaves | HTTP 400 |
| Cannot modify approved | If status == Approved | Can't change approved leave | HTTP 400 |
| Cannot delete approved | If status == Approved | Can't remove approved leave | HTTP 400 |

---

## 📈 Complete Project Coverage Plan

### **Phase 1: Foundation (Completed) ✓**
- [x] Domain entities created
- [x] Database context configured
- [x] DTOs defined
- [x] Validators implemented
- [x] Repository interfaces
- [x] Service layer logic
- [x] API controllers
- [x] Middleware
- [x] Dependency injection

### **Phase 2: Testing (Recommended Next)**

#### **Unit Tests** (for each layer)
```
Domain Tests:
  ✓ Test LeaveStatus enum values
  ✓ Test Employee relationships

Application Tests:
  ✓ Test CreateLeaveRequestValidator rules
  ✓ Test LeaveRequestService methods
  ✓ Test date overlap logic

Infrastructure Tests:
  ✓ Test repository queries
  ✓ Test database operations
```

#### **Integration Tests**
```
  ✓ Test complete request flow (Create → Approve → History)
  ✓ Test with actual database
  ✓ Test exception handling middleware
```

#### **API Tests**
```
  ✓ POST /api/leave-requests (create)
  ✓ GET /api/leave-requests (list)
  ✓ PUT /api/leave-requests/{id} (update)
  ✓ DELETE /api/leave-requests/{id} (delete)
  ✓ POST /api/leave-requests/{id}/approve
  ✓ POST /api/leave-requests/{id}/reject
  ✓ POST /api/leave-requests/{id}/cancel
```

### **Phase 3: Feature Enhancements**

#### **Add Features**
- [ ] Employee endpoints (GET, POST, etc.)
- [ ] Manager dashboard filtering
- [ ] Bulk leave request operations
- [ ] Email notifications on status change
- [ ] Reporting/analytics endpoints
- [ ] Leave balance tracking
- [ ] User authentication/authorization
- [ ] Pagination and sorting

#### **Improve Existing**
- [ ] Add logging (Serilog)
- [ ] Add caching (Redis)
- [ ] Implement soft deletes
- [ ] Add request/response logging
- [ ] Add OpenAPI/Swagger documentation
- [ ] Add rate limiting
- [ ] Add CORS configuration

### **Phase 4: DevOps & Deployment**
- [ ] Docker containerization
- [ ] CI/CD pipeline
- [ ] Database migrations (EF Core)
- [ ] Environment configurations
- [ ] Health check endpoints
- [ ] Performance monitoring
- [ ] Error tracking (Sentry)

---

## 🔗 API Endpoint Reference

### **Base URL**: `http://localhost:5000/api/leave-requests`

| Method | Endpoint | Purpose | Input | Output |
|--------|----------|---------|-------|--------|
| POST | `/` | Create leave request | CreateLeaveRequestDto | LeaveRequestResponseDto |
| GET | `/` | List requests (with filters) | Query: employeeId, status, managerId | LeaveRequestResponseDto[] |
| PUT | `/{id}` | Update request | UpdateLeaveRequestDto | 204 No Content |
| DELETE | `/{id}` | Delete request | - | 204 No Content |
| POST | `/{id}/approve` | Approve request | ReviewLeaveRequestDto | 204 No Content |
| POST | `/{id}/reject` | Reject request | ReviewLeaveRequestDto | 204 No Content |
| POST | `/{id}/cancel` | Cancel request | - | 204 No Content |

---

## 🎯 Key Design Principles Used

### **1. Separation of Concerns**
- Domain = Business rules only
- Application = Use cases and validation
- Infrastructure = Data access
- WebApi = HTTP concerns only

### **2. Dependency Inversion**
- High-level modules don't depend on low-level
- Both depend on abstractions (interfaces)
- Easy to swap implementations

### **3. Single Responsibility**
- LeaveRequestService handles leave logic
- LeaveRequestRepository handles data access
- LeaveRequestsController handles HTTP

### **4. Open/Closed**
- Open for extension (add new validators, services)
- Closed for modification (existing code unchanged)

### **5. Repository Pattern**
- Abstracts data source
- Same interface for database/mock/cache
- Testable without real database

---

## 🚀 How to Extend the System

### **Add New Feature: Leave Balance Tracking**

**Step 1: Add Domain Entity**
```csharp
// Domain/Entities/LeaveBalance.cs
public class LeaveBalance {
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int TotalDays { get; set; }
    public int UsedDays { get; set; }
    public Employee? Employee { get; set; }
}
```

**Step 2: Update DbContext**
```csharp
// Infrastructure/Data/AppDbContext.cs
public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
```

**Step 3: Create Repository Interface**
```csharp
// Application/Interfaces/ILeaveBalanceRepository.cs
public interface ILeaveBalanceRepository {
    Task<LeaveBalance?> GetByEmployeeIdAsync(int employeeId);
    Task UpdateAsync(LeaveBalance balance);
}
```

**Step 4: Create Repository Implementation**
```csharp
// Infrastructure/Repositories/LeaveBalanceRepository.cs
public class LeaveBalanceRepository : ILeaveBalanceRepository { ... }
```

**Step 5: Integrate into Service**
```csharp
// Application/Services/LeaveRequestService.cs
// Check balance before approving leave
```

**Step 6: Create Controller Endpoint**
```csharp
// WebApi/Controllers/LeaveBalancesController.cs
[HttpGet("{employeeId}")]
public async Task<IActionResult> GetBalance(int employeeId) { ... }
```

**Step 7: Register in DI**
```csharp
// WebApi/Program.cs
builder.Services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();
```

---

## 📝 Summary Table

| What | Where | Why | When |
|------|-------|-----|------|
| Business Rules | Domain | Core logic | Always checked |
| Use Cases | Application/Services | Orchestrate operations | Every request |
| Data Access | Infrastructure | Query database | When needed |
| HTTP Handling | WebApi/Controllers | Receive/respond | Per request |
| Validation | Application/Validators | Prevent bad data | Before service |
| Middleware | WebApi/Middlewares | Cross-cutting concerns | Per request |
| DTOs | Application/Dtos | API contracts | Input/output |
| Entities | Domain/Entities | Database models | Persistence |

---

## 🎓 Learning Path

1. **Understand Domain Layer**
   - Read entities and enums
   - Understand business objects

2. **Study Application Layer**
   - Review DTOs (contracts)
   - Study validators (rules)
   - Analyze service (orchestration)

3. **Learn Infrastructure**
   - Study DbContext (EF Core)
   - Review repository (data access)
   - Understand LINQ queries

4. **Explore WebApi**
   - Review controllers (endpoints)
   - Study dependency injection
   - Understand middleware

5. **Trace a Complete Request**
   - Create new leave request
   - Follow code through all layers
   - See data in database

6. **Test Everything**
   - Unit test each layer
   - Integration test workflows
   - API test endpoints

---

**Generated**: 2024 | **Architecture Pattern**: Clean Architecture | **Framework**: .NET 8 | **Database**: SQLite

