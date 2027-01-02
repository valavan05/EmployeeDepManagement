using AutoMapper;
using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;

namespace DepartmentEmployeeCoreAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> AddAsync(EmployeeDto dto)
        {
            var entity = _mapper.Map<Employee>(dto);
            return await _repository.AddAsync(entity);
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            var employeeList = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<EmployeeDto>>(employeeList);
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);
            return employee == null ? null : _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<bool> UpdateAsync(EmployeeDto dto)
        {
            var entity = _mapper.Map<Employee>(dto);
            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
            string? code,
            string? name,
            string? email,
            bool? isActive,
            int? departmentId,
            int pageNumber,
            int pageSize)
        {
            var result = await _repository.GetAllPagedAsync(
                code,
                name,
                email,
                isActive,
                departmentId,
                pageNumber,
                pageSize);

            return new PagedResultDto<EmployeeDto>
            {
                Data = _mapper.Map<IEnumerable<EmployeeDto>>(result.Data),
                TotalRecords = result.TotalRecords
            };
        }
    }
}