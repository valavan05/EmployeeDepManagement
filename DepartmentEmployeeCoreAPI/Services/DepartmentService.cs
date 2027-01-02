using AutoMapper;
using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;

namespace DepartmentEmployeeCoreAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> AddAsync(DepartmentDto dto)
        {
            var entity = _mapper.Map<Department>(dto);
            return await _repository.AddAsync(entity);
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var departmentList = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<DepartmentDto>>(departmentList);
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var department = await _repository.GetByIdAsync(id);
            return department == null ? null : _mapper.Map<DepartmentDto>(department);
        }

        public async Task<bool> UpdateAsync(DepartmentDto dto)
        {
            var entity = _mapper.Map<Department>(dto);
            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<PagedResultDto<DepartmentDto>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var result = await _repository.GetAllPagedAsync(
                code,
                name,
                isActive,
                pageNumber,
                pageSize);

            return new PagedResultDto<DepartmentDto>
            {
                Data = _mapper.Map<IEnumerable<DepartmentDto>>(result.Data),
                TotalRecords = result.TotalRecords
            };
        }
    }
}