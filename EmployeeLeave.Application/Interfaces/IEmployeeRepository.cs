using EmployeeLeave.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> CreateEmployeeAsync(EmployeeCreateDto dto);
        Task<EmployeeDto> GetByIdAsync(int id);
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
    }
}
