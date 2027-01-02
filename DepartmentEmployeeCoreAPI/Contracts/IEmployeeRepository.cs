using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;

namespace DepartmentEmployeeCoreAPI.Contracts;

public interface IEmployeeRepository
{
    Task<int> AddAsync(Employee employee);
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<Employee>> GetAllPagedAsync(
        string? code,
        string? name,
        string? email,
        bool? isActive,
        int? departmentId,
        int pageNumber,
        int pageSize);
}