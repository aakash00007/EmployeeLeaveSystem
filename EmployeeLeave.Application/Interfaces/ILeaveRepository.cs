using EmployeeLeave.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Application.Interfaces
{
    public interface ILeaveRepository
    {
        Task<int> CreateLeaveAsync(CreateLeaveDto dto);
        Task<LeaveDto> GetLeaveByIdAsync(int id);
        Task<IEnumerable<LeaveDto>> GetLeavesByEmployeeAsync(int employeeId);
        Task<IEnumerable<LeaveDto>> GetPendingLeavesForHRAsync();
        Task<IEnumerable<LeaveDto>> GetPendingLeavesForManagerAsync(int managerId);
        Task UpdateLeaveStatusAsync(int leaveId, byte newStatus, int actionByUserId, string actionRole, string comment = null);
    }
}
