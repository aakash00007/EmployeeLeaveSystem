using AutoMapper;
using EmployeeLeave.Application.DTOs;
using EmployeeLeave.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Leave, LeaveDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.Ignore())
                .ForMember(dest => dest.LeaveTypeName, opt => opt.Ignore());

            CreateMap<CreateLeaveDto, Leave>();
            CreateMap<EmployeeCreateDto, Employee>();
        }
    }
}
