using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Application.DTOs
{
    public class EmployeeCreateDto
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public int? ManagerId { get; set; }
        public string Password { get; set; }
    }
}
