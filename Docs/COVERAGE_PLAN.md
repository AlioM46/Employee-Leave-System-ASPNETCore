# Project Coverage & Implementation Plan

## 📊 Executive Summary

**Project**: Employee Leave Management System (Clean Architecture)
**Status**: Foundation Complete ✓
**Current Coverage**: ~60% (Core functionality implemented)
**Remaining Work**: Testing, Documentation, Features, Deployment

---

## ✅ Phase 1: Foundation (COMPLETED)

### Domain Layer ✓
- [x] Employee entity with manager relationships
- [x] LeaveRequest entity with full properties
- [x] LeaveActionHistory entity for audit trail
- [x] LeaveStatus enum (Pending, Approved, Rejected)
- [x] Database relationships configured

**Files Created**:
- Domain/Entities/Employee.cs
- Domain/Entities/LeaveRequest.cs
- Domain/Entities/LeaveActionHistory.cs
- Domain/Enums/LeaveStatus.cs

**Coverage**: 100% of domain logic

---

### Application Layer ✓
- [x] CreateLeaveRequestDto
- [x] UpdateLeaveRequestDto
- [x] ReviewLeaveRequestDto
- [x] LeaveRequestResponseDto
- [x] EmployeeResponseDto
- [x] CreateLeaveRequestValidator
- [x] IEmployeeRepository interface
- [x] ILeaveRequestRepository interface
- [x] LeaveRequestService with 7 methods
- [x] Business logic for all operations

**Files Created**:
- Application/Dtos/LeaveRequestDtos.cs
- Application/Dtos/EmployeeDtos.cs
- Application/Validators/CreateLeaveRequestValidator.cs
- Application/Interfaces/IEmployeeRepository.cs
- Application/Interfaces/ILeaveRequestRepository.cs
- Application/Services/LeaveRequestService.cs

**Coverage**: 100% of primary use cases

---

### Infrastructure Layer ✓
- [x] AppDbContext with EF Core configuration
- [x] Employee DbSet
- [x] LeaveRequest DbSet
- [x] LeaveActionHistory DbSet
- [x] Manager-Subordinate self-referencing relationship
- [x] LeaveRequestRepository implementation
- [x] Database queries (overlapping date check, filtering, etc.)
- [x] SQLite configuration

**Files Created**:
- Infrastructure/Data/AppDbContext.cs
- Infrastructure/Repositories/LeaveRequestRepository.cs

**Coverage**: 100% of data access layer

---

### WebApi Layer ✓
- [x] LeaveRequestsController with 7 endpoints
- [x] Dependency injection setup
- [x] FluentValidation integration
- [x] ExceptionHandlingMiddleware
- [x] appsettings.json configuration
- [x] Program.cs with DI container

**Files Created**:
- WebApi/Controllers/LeaveRequestsController.cs
- WebApi/Middlewares/ExceptionHandlingMiddleware.cs
- WebApi/Program.cs
- WebApi/appsettings.json

**Coverage**: 100% of API layer

---

## 📋 Phase 2: Testing (PRIORITY)

### 2.1 Unit Testing - Domain Layer

**What to test**: Entities, enums, relationships

```csharp
Test: Employee Relationships
├─ Employee has Manager (nullable)
├─ Employee has Subordinates (collection)
└─ Employee has LeaveRequests (collection)

Test: LeaveRequest Properties
├─ Status defaults to Pending
├─ CreatedAt sets to DateTime.UtcNow
├─ ReviewedAt is nullable
└─ Can map to DTO correctly

Test: LeaveActionHistory
├─ Records action taken
├─ Captures timestamp
├─ Captures who performed action
└─ Links to LeaveRequest
```

**Files to Create**:
- Tests/Domain.Tests/Entities/EmployeeTests.cs
- Tests/Domain.Tests/Entities/LeaveRequestTests.cs
- Tests/Domain.Tests/Enums/LeaveStatusTests.cs

**Test Count**: ~15-20 tests
**Estimated Time**: 2-3 hours

---

### 2.2 Unit Testing - Application Layer

**What to test**: DTOs, Validators, Services

#### **Validator Tests**
```csharp
Test: CreateLeaveRequestValidator
├─ Passes with valid data
├─ Fails when EmployeeId <= 0
├─ Fails when StartDate empty
├─ Fails when EndDate empty
├─ Fails when EndDate < StartDate
└─ Fails when EndDate == StartDate - 1 day
```

**Files to Create**:
- Tests/Application.Tests/Validators/CreateLeaveRequestValidatorTests.cs

**Test Count**: ~10-15 tests
**Estimated Time**: 1-2 hours

---

#### **Service Tests**
```csharp
Test: LeaveRequestService.CreateAsync()
├─ Creates leave request successfully
├─ Throws when overlapping dates exist
├─ Sets status to Pending
├─ Creates history entry
├─ Returns mapped DTO
└─ Works with mock repository

Test: LeaveRequestService.ApproveAsync()
├─ Sets status to Approved
├─ Sets ReviewedAt timestamp
├─ Creates history entry
├─ Throws when not found
└─ Works with mock repository

Test: LeaveRequestService.UpdateAsync()
├─ Updates properties
├─ Resets status to Pending
├─ Checks for overlapping dates (excluding current)
├─ Prevents update of approved requests
└─ Creates history entry

Test: LeaveRequestService.DeleteAsync()
├─ Deletes pending requests
├─ Prevents deletion of approved requests
├─ Throws when not found
└─ Works with mock repository

Test: Date Overlap Logic
├─ Detects overlap (existing 10-15, new 12-20)
├─ Detects overlap (existing 20-25, new 15-22)
├─ Detects overlap (existing 10-25, new 15-20)
├─ Allows non-overlapping dates
├─ Excludes rejected requests
└─ Excludes same request when updating
```

**Files to Create**:
- Tests/Application.Tests/Services/LeaveRequestServiceTests.cs

**Test Count**: ~40-50 tests
**Estimated Time**: 4-6 hours

---

### 2.3 Integration Testing

**What to test**: Full flow from API to Database

```csharp
Test: Create Leave Request Flow
├─ POST /api/leave-requests
├─ Validates input
├─ Saves to real database
├─ Returns 201 Created
├─ Response contains correct data
└─ History entry created

Test: Approve Leave Request Flow
├─ POST /api/leave-requests/{id}/approve
├─ Updates database
├─ Returns 204 No Content
└─ History entry shows "Approved"

Test: List Leave Requests with Filters
├─ GET /api/leave-requests?employeeId=1
├─ Returns filtered results
├─ Returns correct count
└─ Data matches database

Test: Error Handling
├─ Invalid employee ID → 400 Bad Request
├─ Leave not found → 404 or 500 (depends on implementation)
├─ Overlapping dates → 400 Bad Request
└─ Database error → 500 Internal Server Error
```

**Files to Create**:
- Tests/Integration.Tests/LeaveRequestsControllerTests.cs
- Tests/Integration.Tests/Fixtures/TestDatabaseFixture.cs
- Tests/Integration.Tests/WebApplicationFactory.cs

**Test Count**: ~30-40 tests
**Estimated Time**: 4-5 hours

---

### 2.4 API Testing

**What to test**: HTTP contracts and behavior

```
Using Postman/Thunder Client or similar:

Test Collection: Leave Requests API

1. CREATE Leave Request
   └─ Positive: Valid data → 201 Created
   └─ Negative: Invalid EmployeeId → 400 Bad Request
   └─ Negative: StartDate > EndDate → 400 Bad Request
   └─ Negative: Overlapping dates → 400 Bad Request

2. GET All Leave Requests
   └─ Positive: No filters → Returns all
   └─ Positive: employeeId filter → Returns for employee
   └─ Positive: status filter → Returns matching status
   └─ Positive: managerId filter → Returns for manager's team

3. GET Leave Request by ID
   └─ Positive: Valid ID → Returns request
   └─ Negative: Invalid ID → 404 Not Found

4. UPDATE Leave Request
   └─ Positive: Valid data → 204 No Content
   └─ Negative: Update approved request → 400 Bad Request
   └─ Negative: New dates overlap → 400 Bad Request

5. DELETE Leave Request
   └─ Positive: Delete pending → 204 No Content
   └─ Negative: Delete approved → 400 Bad Request
   └─ Negative: Not found → 404/500

6. APPROVE Leave Request
   └─ Positive: Valid approval → 204 No Content
   └─ Negative: Request not found → 404/500

7. REJECT Leave Request
   └─ Positive: Valid rejection → 204 No Content
   └─ Negative: Request not found → 404/500

8. CANCEL Leave Request
   └─ Positive: Valid cancel → 204 No Content
   └─ Negative: Request not found → 404/500
```

**Artifacts to Create**:
- Tests/Postman/LeaveManagementAPI.postman_collection.json
- Tests/API/README.md (test instructions)

**Test Count**: ~25-30 scenarios
**Estimated Time**: 3-4 hours

---

### 2.5 Test Summary for Phase 2

| Category | Test Count | Time | Tools |
|----------|-----------|------|-------|
| Unit - Domain | 15-20 | 2-3h | xUnit/NUnit |
| Unit - Application | 50-65 | 5-8h | xUnit, Moq |
| Integration | 30-40 | 4-5h | xUnit, TestContainer |
| API | 25-30 | 3-4h | Postman |
| **Total** | **120-155** | **14-20h** | - |

**Recommended Approach**:
1. Start with Unit tests (easier, faster)
2. Move to Integration tests (require database)
3. Then API tests (validate contracts)
4. Add performance tests later

---

## 🔧 Phase 3: Feature Enhancements

### 3.1 Authentication & Authorization
```
Why: Secure API from unauthorized users
When: After core functionality tested
Implementation:
  ├─ Add JWT tokens
  ├─ Add [Authorize] attributes
  ├─ Role-based access (Employee, Manager, Admin)
  ├─ Add Identity DbSet to context
  └─ Implement login endpoint

Files to Add:
  ├─ WebApi/Controllers/AuthController.cs
  ├─ Domain/Entities/ApplicationUser.cs
  ├─ Application/Services/AuthService.cs
  └─ WebApi/appsettings.cs (JWT config)

Testing: 10-15 tests
Time: 6-8 hours
```

### 3.2 Employee Endpoints
```
Why: Full CRUD for employee management
When: After auth implemented
Endpoints:
  ├─ POST /api/employees (create employee)
  ├─ GET /api/employees (list all)
  ├─ GET /api/employees/{id} (get one)
  ├─ PUT /api/employees/{id} (update)
  ├─ DELETE /api/employees/{id} (delete)
  └─ GET /api/employees/{id}/leave-requests (their leaves)

Files to Add:
  ├─ WebApi/Controllers/EmployeesController.cs
  ├─ Application/Interfaces/IEmployeeRepository.cs (expand)
  ├─ Infrastructure/Repositories/EmployeeRepository.cs
  ├─ Application/Services/EmployeeService.cs
  └─ Application/Dtos/CreateEmployeeDto.cs

Testing: 20-25 tests
Time: 4-6 hours
```

### 3.3 Leave Balance Management
```
Why: Track employee leave entitlements
When: Mid-project
Entities:
  ├─ LeaveBalance (total days, used days, remaining)
  └─ LeaveType (annual, sick, personal)

Features:
  ├─ Deduct balance when leave approved
  ├─ Restore balance when leave rejected
  ├─ Prevent leave if insufficient balance
  ├─ Get balance endpoint
  └─ Annual reset logic

Files to Add:
  ├─ Domain/Entities/LeaveBalance.cs
  ├─ Domain/Entities/LeaveType.cs
  ├─ Domain/Enums/LeaveTypeEnum.cs
  ├─ Application/Services/LeaveBalanceService.cs
  ├─ Infrastructure/Repositories/LeaveBalanceRepository.cs
  └─ WebApi/Controllers/LeaveBalancesController.cs

Testing: 20-30 tests
Time: 8-10 hours
```

### 3.4 Notifications
```
Why: Inform users of status changes
When: After core features working
Implementation:
  ├─ Email notifications (SendGrid/SMTP)
  ├─ In-app notifications (Notification DbSet)
  └─ Optional SMS (Twilio)

Events to trigger:
  ├─ Leave request created
  ├─ Leave approved
  ├─ Leave rejected
  └─ Leave updated

Files to Add:
  ├─ Domain/Entities/Notification.cs
  ├─ Application/Services/NotificationService.cs
  ├─ Application/Interfaces/IEmailService.cs
  ├─ Infrastructure/Services/EmailService.cs
  └─ WebApi/Controllers/NotificationsController.cs

Testing: 15-20 tests
Time: 6-8 hours
```

### 3.5 Reporting & Analytics
```
Why: Business insights from leave data
When: After all core features complete
Reports:
  ├─ Employee leave history
  ├─ Department leave statistics
  ├─ Manager approval metrics
  ├─ Pending requests report
  └─ Leave utilization report

Files to Add:
  ├─ Application/Services/ReportingService.cs
  ├─ WebApi/Controllers/ReportsController.cs
  ├─ Application/Dtos/ReportDtos.cs
  └─ Application/Queries/LeaveReportQuery.cs

Testing: 15-20 tests
Time: 5-7 hours
```

### 3.6 Advanced Filtering & Pagination
```
Why: Handle large datasets efficiently
When: When dataset grows
Features:
  ├─ Pagination (page, pageSize)
  ├─ Sorting (orderBy, orderDirection)
  ├─ Advanced filtering (status, date range)
  ├─ Search (by reason, employee name)
  └─ Export (CSV, Excel)

Files to Add:
  ├─ Application/Common/PaginationParams.cs
  ├─ Application/Common/PagedResult.cs
  ├─ Application/Specifications/LeaveRequestSpecification.cs
  └─ Infrastructure/Repositories/GenericRepository.cs

Testing: 20-25 tests
Time: 4-6 hours
```

---

## 📚 Phase 4: Documentation & DevOps

### 4.1 Code Documentation
```
Files to Create:
├─ README.md (project overview)
├─ ARCHITECTURE.md (detailed architecture)
├─ API.md (endpoint documentation)
├─ SETUP.md (development setup)
├─ CONTRIBUTING.md (guidelines)
└─ XML comments in all public classes
```

### 4.2 API Documentation
```
Tools: Swagger/OpenAPI
Implementation:
  ├─ Add Swashbuckle NuGet package
  ├─ Configure Swagger in Program.cs
  ├─ Add XML comments to controllers
  ├─ Document DTO properties
  └─ Include example requests/responses

Files to Add:
  └─ SwaggerDocumentation.cs
```

### 4.3 Deployment Configuration
```
Files to Create:
├─ Dockerfile (containerization)
├─ docker-compose.yml (local dev environment)
├─ .github/workflows/ci-cd.yml (GitHub Actions)
├─ appsettings.Production.json
├─ appsettings.Staging.json
└─ Health check endpoints
```

### 4.4 Database Migrations
```
Setup:
  ├─ Install: dotnet add Infrastructure/Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools
  ├─ Create initial migration: dotnet ef migrations add InitialCreate
  ├─ Apply migrations: dotnet ef database update
  └─ Document migration strategy

Files to Create:
  ├─ Infrastructure/Migrations/*/InitialCreate.cs
  └─ Infrastructure/Migrations/MigrationExtensions.cs
```

---

## 🎯 Phase 5: Performance & Optimization

### 5.1 Database Performance
```
Optimize:
├─ Add indexes on frequently queried columns
│  ├─ LeaveRequests.EmployeeId
│  ├─ LeaveRequests.Status
│  └─ LeaveRequests.CreatedAt
├─ Add database constraints
├─ Implement query pagination
└─ Profile slow queries

Files to Update:
  └─ Infrastructure/Data/AppDbContext.cs (modelBuilder configuration)
```

### 5.2 Caching
```
Strategy:
├─ Cache employee list (rarely changes)
├─ Cache leave balance (changes after approval)
├─ Invalidate cache on updates
└─ Use distributed cache (Redis)

Implementation:
├─ Add IMemoryCache
├─ Add IDistributedCache
├─ Wrap repository methods
└─ Add cache invalidation logic
```

### 5.3 Logging
```
Setup:
├─ Add Serilog
├─ Log all important operations
├─ Include request/response logging
├─ Add performance metrics
└─ Send to centralized log service

Files to Add:
├─ Infrastructure/Logging/LoggingConfiguration.cs
└─ Middleware/RequestResponseLoggingMiddleware.cs
```

### 5.4 Error Tracking
```
Setup:
├─ Add Sentry integration
├─ Capture exceptions
├─ Include context information
└─ Send alerts for critical errors
```

---

## 📋 Complete Project Timeline

### Week 1-2: Testing Foundation
- **Week 1**: Unit tests (Domain + Application)
- **Week 2**: Integration tests + API tests
- **Total Time**: 20 hours
- **Deliverable**: 150+ passing tests

### Week 3: Authentication
- **Time**: 8 hours
- **Deliverable**: Secure API with JWT

### Week 4: Features
- **Time**: 20 hours
- **Features**: Employee endpoints, Leave balance, Notifications

### Week 5: Advanced Features
- **Time**: 15 hours
- **Features**: Reporting, Pagination, Filtering

### Week 6: DevOps
- **Time**: 12 hours
- **Deliverables**: Docker, CI/CD, Swagger docs

### Week 7-8: Optimization
- **Time**: 16 hours
- **Focus**: Performance, Caching, Logging

**Total Project Time**: ~90 hours
**Team Size Recommendation**: 1-2 developers
**Sprint Duration**: 2 weeks

---

## 🚀 Recommended Priority Order

### **CRITICAL (Do First)**
1. ✅ Phase 1 - Foundation (DONE)
2. 🔴 Phase 2 - Testing (START HERE)
3. 🔴 Phase 4.1 - Documentation
4. 🔴 Phase 4.2 - Swagger/API Docs

### **IMPORTANT (Do Next)**
5. 🟡 Phase 3.1 - Authentication
6. 🟡 Phase 3.2 - Employee Management
7. 🟡 Phase 4.3 - Deployment Setup

### **NICE-TO-HAVE (Do Later)**
8. 🟢 Phase 3.3 - Leave Balance
9. 🟢 Phase 3.4 - Notifications
10. 🟢 Phase 5 - Optimization
11. 🟢 Phase 3.5 - Reporting

---

## ✅ Quality Metrics

### **Code Coverage Target**: 85%+
- Unit tests: 95%+ coverage
- Integration tests: 70%+ coverage
- Overall: 85%+ coverage

### **Performance Targets**
- API response time: < 200ms (95th percentile)
- Database query time: < 100ms
- No memory leaks in long-running tests

### **Security Checklist**
- [ ] Input validation on all endpoints
- [ ] SQL injection prevention (using EF Core)
- [ ] Authentication implemented
- [ ] Authorization checks in place
- [ ] Sensitive data not logged
- [ ] CORS properly configured
- [ ] Rate limiting implemented

### **Maintainability**
- [ ] Code follows Clean Architecture
- [ ] No circular dependencies
- [ ] Dependency injection used throughout
- [ ] Comments on complex logic
- [ ] Consistent naming conventions
- [ ] No code duplication

---

## 📊 Coverage Checklist by Layer

### **Domain Layer**
- [x] Entities defined
- [x] Enums created
- [x] Relationships configured
- [ ] Complex logic (if any) tested

### **Application Layer**
- [x] DTOs created
- [x] Validators implemented
- [x] Services written
- [x] Repository interfaces defined
- [ ] Unit tests written
- [ ] Service tests written
- [ ] DTO mapping tested

### **Infrastructure Layer**
- [x] DbContext configured
- [x] Repository implementations
- [x] Database queries
- [ ] Integration tests
- [ ] Migration strategy
- [ ] Connection pooling configured

### **WebApi Layer**
- [x] Controllers created
- [x] Routes defined
- [x] Middleware configured
- [x] DI setup
- [ ] API tests
- [ ] Documentation
- [ ] Error handling tested

---

## 🎓 Learning Resources

### **For Team Members**
1. Read: WORKFLOW.md (this document provides that)
2. Read: DIAGRAMS.md (visual understanding)
3. Review: Existing code in each layer
4. Study: Clean Architecture patterns
5. Practice: Write unit test
6. Practice: Add new feature

### **External Resources**
- Microsoft docs: docs.microsoft.com/dotnet
- Clean Architecture: blog.cleancoder.com
- EF Core: docs.microsoft.com/ef
- Unit Testing: xunit.net
- Moq: github.com/moq/moq4

---

## 📞 Contact & Support

For questions on:
- **Architecture**: Review WORKFLOW.md → DIAGRAMS.md
- **Code**: Check existing implementation
- **Features**: Check DIAGRAMS.md flow diagrams
- **Testing**: Review test examples above

---

**Created**: 2024 | **Architecture**: Clean Architecture | **Framework**: .NET 8

