using Application.Dtos.Employees;
using Application.Dtos.LeaveRequests;
using Application.Interfaces.Services;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;



public class LeaveRequestService(ILeaveRequestRepository _leaveRequestRepository, ILeaveActionHistoryRepository _leaveActionHistoryRepository, IEmployeeRepository _employeeRepository) : ILeaveRequestService

{
    public async Task<bool> CancelLeaveRequestAsync(int id, int employeeId)
    {
        LeaveRequest leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);

        if (leaveRequest == null || leaveRequest.EmployeeId != employeeId)
        {
            return false;
        }

        if (leaveRequest.Status != LeaveRequestStatus.Pending)
        {
            throw new InvalidOperationException("لا يمكنك إلغاء طلب تم اتخاذ قرار فيه من قبل الإدارة.");
        }

        leaveRequest.Status = LeaveRequestStatus.Cancelled;
        await _leaveRequestRepository.UpdateAsync(leaveRequest);

        // var newLeaveActionHistory = new Domain.Entities.LeaveActionHistory
        // {
        //     LeaveRequestId = leaveRequest.Id,
        //     Action = LeaveRequestStatus.Cancelled.ToString(),
        //     CreatedAt = DateTime.UtcNow,
        //     CreatedBy = employeeId
        // };
        // await _leaveActionHistoryRepository.AddAsync(newLeaveActionHistory);

        bool isSaved = await _leaveRequestRepository.SaveChangesAsync();

        return isSaved;
    }
    public async Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto dto)
    {

        Employee emp = await _employeeRepository.GetWithLeaveRequestsAsync(dto.EmployeeId);

        if (emp == null)
        {
            throw new InvalidOperationException("الموظف غير موجود.");
        }



        bool hasOverlappingLeave = emp.LeaveRequests.Any((lr) =>
        {
            return (lr.Status == LeaveRequestStatus.Pending || lr.Status == LeaveRequestStatus.Approved) && dto.StartDate <= lr.EndDate && dto.EndDate >= lr.StartDate;
        });

        if (hasOverlappingLeave)
        {
            throw new InvalidOperationException("لديك طلب إجازة قائم بالفعل.");
        }

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = LeaveRequestStatus.Pending
        };
        await _leaveRequestRepository.AddAsync(leaveRequest);


        await _leaveRequestRepository.SaveChangesAsync();
        return new LeaveRequestResponseDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status.ToString()
        };

    }

    public async Task<bool> DeleteAsync(int id)
    {

        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
        if (leaveRequest == null)
        {
            return false;
        }

        if (leaveRequest.Status == LeaveRequestStatus.Approved)
        {
            throw new InvalidOperationException("لا يمكنك حذف طلب مقبول.");
        }

        await _leaveRequestRepository.DeleteAsync(leaveRequest);
        await _leaveRequestRepository.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<LeaveRequestResponseDto>> GetAllAsync(LeaveRequestQueryDto query)
    {
        var leaveRequests = await _leaveRequestRepository.GetAllAsync(query);
        return leaveRequests.Select(lr => new LeaveRequestResponseDto
        {
            Id = lr.Id,
            EmployeeId = lr.EmployeeId,
            StartDate = lr.StartDate,
            EndDate = lr.EndDate,
            Reason = lr.Reason,
            Status = lr.Status.ToString()
        });
    }

    public async Task<LeaveRequestResponseDto?> GetByIdAsync(int id)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
        if (leaveRequest == null)
        {
            return null;
        }

        return new LeaveRequestResponseDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status.ToString()
        };
    }

    public async Task<bool> ProcessManagerUpdateAsync(int id, ManagerStatusUpdateDto dto, LeaveRequestStatus newStatus)
    {
        LeaveRequest leaveRequest = await _leaveRequestRepository.GetByIdWithEmployeeAsync(id);

        if (leaveRequest == null)
        {
            return false;
        }

        if (leaveRequest.Status == LeaveRequestStatus.Approved || leaveRequest.Status == LeaveRequestStatus.Cancelled)
        {
            // based on Business Rules, leave requests with Approved or Cancelled status cannot be updated by the manager
            // if I am who chose the business rules, I would say : leaveRequest.Status != pending => return false;
            throw new InvalidOperationException("لا يمكنك تعديل حالة طلب تم الغاءه او الموافقة عليه..");
        }

        // if (!Enum.TryParse(status, true, out LeaveRequestStatus parsedStatus))
        // {
        //     throw new ArgumentException("حالة الطلب المرسلة غير صحيحة.");
        // }




        // Later On, we can the this process by validating the Auth User ID. (Authorization)

        if (leaveRequest.Employee.ManagerId != dto.ManagerId)
        {
            throw new InvalidOperationException("لا يمكنك تعديل طلب لم تكن مسؤولاً عنه.");
        }

        leaveRequest.Status = newStatus;
        await _leaveRequestRepository.UpdateAsync(leaveRequest);
        if (newStatus == LeaveRequestStatus.Approved || newStatus == LeaveRequestStatus.Rejected)
        {


            var newLeaveActionHistory = new Domain.Entities.LeaveActionHistory
            {
                LeaveRequestId = leaveRequest.Id,
                Action = newStatus.ToString(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.ManagerId,
                Comment = dto.Comment
            };
            await _leaveActionHistoryRepository.AddAsync(newLeaveActionHistory);

        }
        bool isSaved = await _leaveRequestRepository.SaveChangesAsync();

        return isSaved;
    }
    public async Task<LeaveRequestResponseDto> UpdateAsync(int Id, LeaveRequestUpdateDto dto, int userId)
    {
        LeaveRequest leaveRequest = await _leaveRequestRepository.GetByIdAsync(Id);
        if (leaveRequest == null)
        {
            throw new InvalidOperationException("لم يتم العثور على طلب الإجازة المطلوب.");
        }


        if (leaveRequest.Status == LeaveRequestStatus.Approved)
        {
            throw new InvalidOperationException("لا يمكنك تعديل طلب مقبول.");
        }

        // since leaveRequest.EmployeeId is Foreign Key, no needed to check if employee exists, 
        // because if it is not exist, the leaveRequest will not be exist as well, and we already 
        // check that in the first line of this method by checking if leaveRequest is null or not
        if (leaveRequest.EmployeeId != userId)
        {
            throw new InvalidOperationException("لا يمكنك تعديل طلب إجازة لا يخصك.");
        }

        if (dto.StartDate.HasValue)
            leaveRequest.StartDate = dto.StartDate.Value;

        if (dto.EndDate.HasValue)
            leaveRequest.EndDate = dto.EndDate.Value;

        if (!string.IsNullOrEmpty(dto.Reason))
            leaveRequest.Reason = dto.Reason;

        await _leaveRequestRepository.UpdateAsync(leaveRequest);
        await _leaveRequestRepository.SaveChangesAsync();

        return new LeaveRequestResponseDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status.ToString()
        };
    }
}