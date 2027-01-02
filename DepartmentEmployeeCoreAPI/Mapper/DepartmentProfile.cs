using AutoMapper;
using DepartmentEmployeeCoreAPI.Entities;
using DepartmentEmployeeCoreAPI.DTO;

namespace DepartmentEmployeeCoreAPI.Mapper;

public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department, DepartmentDto>().ReverseMap();
    }
}