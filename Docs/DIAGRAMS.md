# Architecture & Flow Diagrams

## 🏗️ Clean Architecture Layers Visualization

```
┌─────────────────────────────────────────────────────────────────┐
│                        WEBAPI LAYER                             │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  HTTP Requests/Responses                                │  │
│  │  - LeaveRequestsController                              │  │
│  │  - ExceptionHandlingMiddleware                          │  │
│  │  - Dependency Injection Setup                           │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│                    APPLICATION LAYER                            │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Business Use Cases & Orchestration                     │  │
│  │  - LeaveRequestService (Core Logic)                     │  │
│  │  - Validators (FluentValidation)                        │  │
│  │  - DTOs (Data Contracts)                                │  │
│  │  - Repository Interfaces (Abstractions)                 │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│                   INFRASTRUCTURE LAYER                          │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Data Access & External Services                        │  │
│  │  - LeaveRequestRepository (Implementation)              │  │
│  │  - AppDbContext (Entity Framework)                      │  │
│  │  - Database Queries (LINQ/SQL)                          │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│                    DOMAIN LAYER                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Core Business Objects (NO Dependencies)                │  │
│  │  - Employee Entity                                      │  │
│  │  - LeaveRequest Entity                                  │  │
│  │  - LeaveActionHistory Entity                            │  │
│  │  - LeaveStatus Enum                                     │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓
                     ┌───────────────┐
                     │   SQLITE DB   │
                     └───────────────┘
```

---

## 🔄 Request Flow Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│ 1. HTTP Client (Postman, Browser, Mobile App, etc.)             │
└─────────────────────────────────────────────────────────────────┘
                              ↓
                    POST /api/leave-requests
                    {CreateLeaveRequestDto}
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 2. WEBAPI LAYER                                                 │
│                                                                 │
│ LeaveRequestsController.Create()                               │
│   │                                                             │
│   ├─→ Deserialize JSON → CreateLeaveRequestDto                │
│   ├─→ Validate model (automatic by FluentValidation)          │
│   └─→ Call _service.CreateAsync(dto)                          │
└─────────────────────────────────────────────────────────────────┘
                              ↓
         ┌───────────────────────────────────────┐
         │ 3. VALIDATION (CreateLeaveRequestValidator)
         │                                        │
         │ • EmployeeId > 0?                      │
         │ • StartDate not empty?                 │
         │ • EndDate not empty?                   │
         │ • EndDate >= StartDate?                │
         │                                        │
         │ If FAIL → Return 400 Bad Request       │
         │ If PASS → Continue                     │
         └───────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 4. APPLICATION LAYER (LeaveRequestService)                      │
│                                                                 │
│ CreateAsync(CreateLeaveRequestDto dto)                         │
│   │                                                             │
│   ├─→ Check for overlapping leave requests                    │
│   │   └─→ Call _repository.HasOverlappingRequestAsync()       │
│   │                                                             │
│   ├─→ If overlapping → Throw InvalidOperationException        │
│   │                                                             │
│   ├─→ Create LeaveRequest entity:                             │
│   │   {                                                        │
│   │     EmployeeId: dto.EmployeeId                            │
│   │     StartDate: dto.StartDate                              │
│   │     EndDate: dto.EndDate                                  │
│   │     Reason: dto.Reason                                    │
│   │     Status: LeaveStatus.Pending (DEFAULT)                 │
│   │     CreatedAt: DateTime.UtcNow (DEFAULT)                  │
│   │   }                                                        │
│   │                                                             │
│   ├─→ Add to repository                                        │
│   ├─→ Add history entry ("Created")                           │
│   └─→ Save changes                                             │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 5. INFRASTRUCTURE LAYER (LeaveRequestRepository)                │
│                                                                 │
│ AddAsync(LeaveRequest leaveRequest)                            │
│   └─→ _context.LeaveRequests.AddAsync(leaveRequest)           │
│                                                                 │
│ AddHistoryAsync(LeaveActionHistory history)                    │
│   └─→ _context.LeaveHistories.AddAsync(history)              │
│                                                                 │
│ SaveChangesAsync()                                              │
│   └─→ _context.SaveChangesAsync()                             │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 6. DATABASE LAYER (SQLite)                                      │
│                                                                 │
│ INSERT INTO LeaveRequests (EmployeeId, StartDate, ...)        │
│ INSERT INTO LeaveActionHistories (LeaveRequestId, Action, ...) │
│                                                                 │
│ TRANSACTION COMMITTED ✓                                        │
└─────────────────────────────────────────────────────────────────┘
                              ↓
                    ← Service returns
                LeaveRequestResponseDto
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 7. WEBAPI LAYER (Response)                                      │
│                                                                 │
│ HTTP 201 Created                                                │
│ Location: /api/leave-requests?employeeId=1                     │
│ Body: { id, employeeId, startDate, endDate, ... }              │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│ 8. Client Receives Response                                     │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🔗 Database Relationship Diagram

```
┌──────────────────────┐
│     EMPLOYEES        │
├──────────────────────┤
│ id (PK)             │
│ name                │
│ email               │
│ department          │
│ managerId (FK)  ────┼──┐
└──────────────────────┘  │
         ▲                │
         │                │
         └────────────────┘
         (Self-referencing)
         Manager-Subordinate
         Relationship


┌──────────────────────┐         ┌─────────────────────┐
│  LEAVEREQUESTS       │◄────────│    EMPLOYEES        │
├──────────────────────┤   FK    ├─────────────────────┤
│ id (PK)             │         │ id (PK)            │
│ employeeId (FK) ────┼─────────→ (relations to many)│
│ startDate           │         └─────────────────────┘
│ endDate             │
│ reason              │
│ status              │
│ createdAt           │
│ reviewedAt          │
└──────────────────────┘
         ▲
         │ FK
         │
┌──────────────────────────┐
│ LEAVEACTIONHISTORIES     │
├──────────────────────────┤
│ id (PK)                 │
│ leaveRequestId (FK)     │
│ action (string)         │
│ comment (nullable)      │
│ createdAt               │
│ createdBy               │
└──────────────────────────┘

Relationship Types:
- Employee ←→ Manager: One-to-Many (Self)
- Employee ←→ LeaveRequest: One-to-Many
- LeaveRequest ←→ LeaveActionHistory: One-to-Many
```

---

## 📊 State Diagram for Leave Request

```
┌──────────────┐
│   CREATED    │
│   (Initial)  │
└──────┬───────┘
       │
       │ POST /api/leave-requests
       ↓
┌──────────────────────┐
│     PENDING          │
│  (Status = 1)        │
│                      │
│ Can be:              │
│ • Updated            │
│ • Deleted            │
│ • Approved           │
│ • Rejected           │
└──────┬─────────┬─────┘
       │         │
PUT    │         │ POST /approve
       │         │ + manager approval
       ↓         ↓
   ┌────────┐  ┌──────────────┐
   │PENDING │  │  APPROVED    │
   │(reset) │  │ (Status = 2) │
   └────────┘  └──────┬───────┘
       ▲               │
       │               │ ✓ Immutable
       │               │ ✓ Cannot be
       │               │   modified/deleted
       │               │
       │         ┌─────┴──────────────┐
       │         │ Cannot transition  │
       │         │ from here          │
       │         │                    │
       └─────────────────────────────┘
       
       POST /reject
       + manager rejection
       ↓
┌──────────────────────┐
│    REJECTED          │
│  (Status = 3)        │
│                      │
│ Terminal State       │
│ • Cannot be modified │
│ • Cannot be approved │
│ • Cannot be deleted  │
└──────────────────────┘
```

---

## 🔀 Service Method Flow Diagram

```
LeaveRequestService
│
├─→ CreateAsync(CreateLeaveRequestDto)
│   ├─→ Validate with CreateLeaveRequestValidator
│   ├─→ HasOverlappingRequestAsync() [check DB]
│   ├─→ Create LeaveRequest entity
│   ├─→ AddAsync()
│   ├─→ AddHistoryAsync(Action: "Created")
│   └─→ SaveChangesAsync()
│       └─→ Return LeaveRequestResponseDto
│
├─→ UpdateAsync(int id, UpdateLeaveRequestDto)
│   ├─→ GetByIdAsync(id)
│   ├─→ Check: Status != Approved [BUSINESS RULE]
│   ├─→ HasOverlappingRequestAsync(new dates) [check DB]
│   ├─→ Update properties
│   ├─→ Reset Status to Pending [BUSINESS RULE]
│   ├─→ Update()
│   ├─→ AddHistoryAsync(Action: "Updated")
│   └─→ SaveChangesAsync()
│
├─→ ApproveAsync(int id, ReviewLeaveRequestDto)
│   ├─→ GetByIdAsync(id)
│   ├─→ Set Status = Approved
│   ├─→ Set ReviewedAt = DateTime.UtcNow
│   ├─→ Update()
│   ├─→ AddHistoryAsync(Action: "Approved")
│   └─→ SaveChangesAsync()
│
├─→ RejectAsync(int id, ReviewLeaveRequestDto)
│   ├─→ GetByIdAsync(id)
│   ├─→ Set Status = Rejected
│   ├─→ Set ReviewedAt = DateTime.UtcNow
│   ├─→ Update()
│   ├─→ AddHistoryAsync(Action: "Rejected")
│   └─→ SaveChangesAsync()
│
├─→ DeleteAsync(int id)
│   ├─→ GetByIdAsync(id)
│   ├─→ Check: Status != Approved [BUSINESS RULE]
│   ├─→ Delete()
│   └─→ SaveChangesAsync()
│
├─→ GetAllAsync(employeeId?, status?, managerId?)
│   ├─→ Build LINQ query with filters
│   ├─→ Execute query
│   └─→ Return LeaveRequestResponseDto[]
│
└─→ CancelAsync(int id)
    ├─→ GetByIdAsync(id)
    ├─→ Delete()
    └─→ SaveChangesAsync()
```

---

## 🔌 Dependency Injection Graph

```
WebApplication Builder
         ↓
┌────────────────────────────────────────┐
│ Dependency Injection Container         │
├────────────────────────────────────────┤
│                                        │
│ AppDbContext                           │
│ ├─→ Lifetime: Scoped (per request)    │
│ ├─→ Configured with SQLite            │
│ └─→ Manages DB connections            │
│                                        │
│ ILeaveRequestRepository ←─────────────┐│
│ (Interface/Abstraction)               ││
│ ├─→ Lifetime: Scoped                  ││
│ └─→ Implemented by: ┐                 ││
│                     ↓                 ││
│    LeaveRequestRepository             ││
│    (Concrete Implementation)          ││
│    ├─→ Depends on: AppDbContext       ││
│    └─→ Injected via constructor       ││
│                                       ││
│ LeaveRequestService                   ││
│ ├─→ Lifetime: Scoped                  ││
│ ├─→ Depends on: ILeaveRequestRepository
│ └─→ Injected via constructor          ││
│                                       ││
│ LeaveRequestsController               ││
│ ├─→ Dependency: LeaveRequestService   ││
│ └─→ Injected via constructor          ││
│                                       ││
└────────────────────────────────────────┘
         ↓
  HTTP Request Arrives
         ↓
  Container creates instances:
  1. AppDbContext (new)
  2. LeaveRequestRepository (new)
  3. LeaveRequestService (new)
  4. LeaveRequestsController (new)
         ↓
  Request Processing
         ↓
  Response Sent
         ↓
  Container disposes instances
  (end of request scope)
```

---

## 🛡️ Exception Handling Middleware Flow

```
HTTP Request arrives
         ↓
ExceptionHandlingMiddleware.InvokeAsync()
         ↓
try {
    await _next(context)  ← Execute remaining middleware/controller
}
         ↓
Exception thrown?
         ├─ NO → Response sent normally
         │
         └─ YES → catch (Exception ex)
                    ↓
              Set context.Response.ContentType = "application/json"
                    ↓
              Check exception type:
                    ├─ InvalidOperationException?
                    │  └─→ HTTP 400 Bad Request
                    │      (Client error - their fault)
                    │
                    └─ Other Exception?
                       └─→ HTTP 500 Internal Server Error
                           (Server error - our fault)
                    ↓
              Response body:
              {
                "message": "Error description"
              }
                    ↓
              Send response to client
```

---

## 📈 Data Flow for Overlapping Leave Check

```
User requests leave: Jan 15-20

LeaveRequestService.CreateAsync()
         ↓
repository.HasOverlappingRequestAsync(
    employeeId = 1,
    startDate = Jan 15,
    endDate = Jan 20
)
         ↓
DATABASE QUERY:
SELECT COUNT(*) FROM LeaveRequests
WHERE EmployeeId = 1
  AND Status != Rejected
  AND (
    (StartDate >= Jan 15 AND StartDate <= Jan 20)  -- Case 1: Existing starts during
    OR
    (EndDate >= Jan 15 AND EndDate <= Jan 20)      -- Case 2: Existing ends during
    OR
    (StartDate <= Jan 15 AND EndDate >= Jan 20)    -- Case 3: Existing spans all
  )
         ↓
Results:
┌────────────────────────────────────┐
│ Existing Leave Request             │
│ Jan 10-18 (Pending) → OVERLAP!     │
│ ✗ Cannot create                    │
└────────────────────────────────────┘

OR

┌────────────────────────────────────┐
│ No overlapping found               │
│ ✓ Allowed to proceed               │
└────────────────────────────────────┘
```

---

## 🔐 Validation Pipeline

```
HTTP POST Request
{
  "employeeId": 1,
  "startDate": "2024-01-15",
  "endDate": "2024-01-20",
  "reason": "Personal"
}
         ↓
┌─────────────────────────────┐
│ LAYER 1: Model Validation   │
│ (Automatic, Framework)      │
│                             │
│ Deserialize JSON            │
│ └─→ CreateLeaveRequestDto   │
└─────────────────────────────┘
         ↓
    Validation PASSED?
         │
    YES ↓
┌─────────────────────────────┐
│ LAYER 2: Rule Validation    │
│ (CreateLeaveRequestValidator)
│                             │
│ ✓ EmployeeId > 0?           │
│ ✓ StartDate not empty?      │
│ ✓ EndDate not empty?        │
│ ✓ EndDate >= StartDate?     │
└─────────────────────────────┘
         ↓
    Validation PASSED?
         │
    YES ↓
┌──────────────────────────────┐
│ LAYER 3: Business Validation │
│ (LeaveRequestService)        │
│                              │
│ ✓ No overlapping dates?      │
│ ✓ Status checks?             │
│ ✓ Manager authorization?     │
└──────────────────────────────┘
         ↓
    All Validation PASSED?
         │
    YES ↓
  CREATE in database
         │
    NO ↓
  Return 400 Bad Request
  + error message
```

---

## 🎯 Complete Request Lifecycle

```
┌────────────────────────────────────────────────────┐
│ REQUEST LIFECYCLE (T = Time)                       │
└────────────────────────────────────────────────────┘

T0: Client sends HTTP POST
T1: Server receives request
T2: Route to LeaveRequestsController.Create()
T3: ExceptionHandlingMiddleware wraps execution
T4: Deserialize CreateLeaveRequestDto from JSON
T5: LeaveRequestValidator runs (FluentValidation)
T6: Call LeaveRequestService.CreateAsync()
T7: Check for overlapping leave dates (DB query)
T8: Create LeaveRequest entity object (in memory)
T9: Repository.AddAsync() (stage for insert)
T10: Repository.AddHistoryAsync() (stage for insert)
T11: Repository.SaveChangesAsync() (COMMIT to DB)
T12: Map entity to LeaveRequestResponseDto
T13: Return DTO to controller
T14: Convert DTO to JSON
T15: Set HTTP 201 Created status
T16: Send response to client
T17: Server disposes scoped dependencies
T18: Connection returned to pool

Total time: ~50-100ms (depending on DB speed)

Error handling:
At any point, if exception thrown:
  → ExceptionHandlingMiddleware catches it
  → Convert to HTTP response
  → Send error to client
  → End request
```

---

## 🔄 Leave Approval Workflow Timeline

```
Day 1 - Employee creates leave request
├─ POST /api/leave-requests
├─ Status: Pending
├─ History: Created
└─ Notification sent to manager

Day 2-3 - Manager reviews
├─ GET /api/leave-requests?managerId=5
├─ Manager sees pending requests
└─ Decides to approve or reject

Day 3 - Manager approves
├─ POST /api/leave-requests/101/approve
├─ Status: Approved ← Status changed
├─ ReviewedAt: 2024-01-11T10:30:00Z ← Timestamp
├─ History added: Approved + comment
└─ Notification sent to employee

Day 4-14 - Employee on leave
├─ Leave period active
├─ System prevents overlapping new requests
└─ Status remains Approved (immutable)

Day 15+ - Leave completed
├─ Reporting can include this leave
├─ Cannot be modified
├─ History preserved for audit
└─ Data retained for compliance
```

---

## 📋 Complete API Call Examples

### **Example 1: Create Leave Request**
```
REQUEST:
POST /api/leave-requests
Content-Type: application/json

{
  "employeeId": 1,
  "startDate": "2024-01-15",
  "endDate": "2024-01-20",
  "reason": "Personal leave"
}

RESPONSE (201 Created):
Location: /api/leave-requests?employeeId=1
Content-Type: application/json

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

### **Example 2: Approve Leave Request**
```
REQUEST:
POST /api/leave-requests/101/approve
Content-Type: application/json

{
  "comment": "Approved - Coverage arranged"
}

RESPONSE (204 No Content):
(Empty body)
```

### **Example 3: List Leave Requests with Filters**
```
REQUEST:
GET /api/leave-requests?managerId=5&status=Pending

RESPONSE (200 OK):
[
  {
    "id": 101,
    "employeeId": 1,
    "startDate": "2024-01-15T00:00:00",
    "endDate": "2024-01-20T00:00:00",
    "reason": "Personal leave",
    "status": "Pending",
    "createdAt": "2024-01-10T09:00:00Z",
    "reviewedAt": null
  },
  {
    "id": 102,
    "employeeId": 2,
    "startDate": "2024-01-22T00:00:00",
    "endDate": "2024-01-25T00:00:00",
    "reason": "Sick leave",
    "status": "Pending",
    "createdAt": "2024-01-11T10:00:00Z",
    "reviewedAt": null
  }
]
```

### **Example 4: Error Response**
```
REQUEST:
POST /api/leave-requests
{
  "employeeId": 0,  ← Invalid
  "startDate": "2024-01-15",
  "endDate": "2024-01-20"
}

RESPONSE (400 Bad Request):
{
  "message": "معرف الموظف غير صحيح."
}
```

