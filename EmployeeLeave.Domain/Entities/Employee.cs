using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Domain.Entities
{
    public class Employee : IdentityUser<int>
    {
        public string FullName { get; set; }
        public int? ManagerId { get; set; }  // FK to Employees.Id (Manager)
        public string RoleName { get; set; } // convenient copy of role name
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
