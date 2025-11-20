using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Domain.Enums
{
    public enum LeaveStatus : byte
    {
        Pending = 0,
        Partial = 1,
        Approved = 2,
        Rejected = 3
    }
}
