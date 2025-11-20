using EmployeeLeave.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Domain.Entities
{
    public class Leave
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Days { get; set; }
        public string Reason { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public int? HRApprovedBy { get; set; }
        public DateTime? HRApprovedAt { get; set; }
        public int? ManagerApprovedBy { get; set; }
        public DateTime? ManagerApprovedAt { get; set; }
        public int? AdminActionBy { get; set; }
        public DateTime? AdminActionAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
