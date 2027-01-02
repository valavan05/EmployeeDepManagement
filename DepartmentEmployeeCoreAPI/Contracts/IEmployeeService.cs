using DepartmentEmployeeCoreAPI.DTO;

namespace DepartmentEmployeeCoreAPI.Contracts
{
    public interface IEmployeeService
    {
        Task<int> AddAsync(EmployeeDto employee);

        Task<IEnumerable<EmployeeDto>> GetAllAsync();

        Task<EmployeeDto?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(EmployeeDto employee);

        Task<bool> DeleteAsync(int id);

        Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
            string? code,
            string? name,
            string? email,
            bool? isActive,
            int? departmentId,
            int pageNumber,
            int pageSize);
    }
}