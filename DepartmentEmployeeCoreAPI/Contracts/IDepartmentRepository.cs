using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;

namespace DepartmentEmployeeCoreAPI.Contracts;

public interface IDepartmentRepository
{
    Task<int> AddAsync(Department department);
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Department department);
    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<Department>> GetAllPagedAsync(
        string? code,
        string? name,
        bool? isActive,
        int pageNumber,
        int pageSize);
}