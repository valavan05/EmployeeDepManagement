using DepartmentEmployeeCoreAPI.DTO;

namespace DepartmentEmployeeCoreAPI.Contracts
{
    public interface IDepartmentService
    {
        Task<int> AddAsync(DepartmentDto department);

        Task<IEnumerable<DepartmentDto>> GetAllAsync();

        Task<DepartmentDto?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(DepartmentDto department);

        Task<bool> DeleteAsync(int id);

        Task<PagedResultDto<DepartmentDto>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}