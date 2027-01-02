using AutoMapper;
using DepartmentEmployeeCoreAPI.Entities;
using DepartmentEmployeeCoreAPI.DTO;

namespace DepartmentEmployeeCoreAPI.Mapper;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
    }
}