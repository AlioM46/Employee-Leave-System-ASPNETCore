using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos.LeaveRequests;
using Domain.Enums;


namespace Api.Controllers;


[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController(ILeaveRequestService _leaveRequestService) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateLeaveRequest([FromBody] CreateLeaveRequestDto dto)
    {
        var leaveRequest = await _leaveRequestService.CreateAsync(dto);
        return Ok(leaveRequest);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLeaveRequestById(int id)
    {
        var leaveRequest = await _leaveRequestService.GetByIdAsync(id);
        return Ok(leaveRequest);
    }
    [HttpGet]
    public async Task<IActionResult> GetAllLeaveRequests([FromQuery] LeaveRequestQueryDto query)
    {
        var leaveRequests = await _leaveRequestService.GetAllAsync(query);
        return Ok(leaveRequests);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLeaveRequest(int id, [FromBody] LeaveRequestUpdateDto dto, int UserId)
    {
        var leaveRequest = await _leaveRequestService.UpdateAsync(id, dto, UserId);
        return Ok(leaveRequest);
    }



    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLeaveRequest(int id)
    {
        var isDeleted = await _leaveRequestService.DeleteAsync(id);
        if (isDeleted)
        {
            return NoContent();
        }
        else
        {
            return NotFound();
        }
    }


    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveLeaveRequest(int id, [FromBody] ManagerStatusUpdateDto dto)
    {

        bool isSaved = await _leaveRequestService.ProcessManagerUpdateAsync(id, dto, LeaveRequestStatus.Approved);
        return isSaved ? Ok("Approved Successfully.") : BadRequest("Failed to approve leave request.");

    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectLeaveRequest(int id, [FromBody] ManagerStatusUpdateDto dto)
    {

        bool isSaved = await _leaveRequestService.ProcessManagerUpdateAsync(id, dto, LeaveRequestStatus.Rejected);

        return isSaved ? Ok("Rejected Successfully.") : BadRequest("Failed to reject leave request.");
    }


    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelLeaveRequest(int id, [FromQuery] int employeeId)
    {
        var isCancelled = await _leaveRequestService.CancelLeaveRequestAsync(id, employeeId);
        return isCancelled ? Ok("Leave request cancelled successfully.") : BadRequest("Failed to cancel leave request.");
    }

}