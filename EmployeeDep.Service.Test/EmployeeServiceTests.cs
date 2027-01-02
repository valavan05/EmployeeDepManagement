using AutoMapper;
using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;
using DepartmentEmployeeCoreAPI.Mapper;
using DepartmentEmployeeCoreAPI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeDep.Service.Test
{
    public class EmployeeServiceTests
    {
        public EmployeeServiceTests()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAutoMapper(cfg => cfg.AddProfile<EmployeeProfile>());
            var serviceProvider = services.BuildServiceProvider();
            _mapper = serviceProvider.GetRequiredService<IMapper>();

            _service = new EmployeeService(
                _repositoryMock.Object,
                _mapper);
        }

        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly IMapper _mapper;
        private readonly EmployeeService _service;

        [Fact]
        public async Task AddAsync_ShouldMapDtoAndReturnRepositoryId()
        {
            // Arrange
            var dto = new EmployeeDto
            {
                Code = "EMP001",
                Name = "John Doe",
                Email = "john@example.com",
                Mobile = "1234567890",
                Salary = 50000,
                JoiningDate = DateTime.Now,
                DepartmentId = 1,
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Employee>()))
                .ReturnsAsync(101);

            // Act
            var result = await _service.AddAsync(dto);

            // Assert
            Assert.Equal(101, result);

            _repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Employee>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedEmployees()
        {
            // Arrange
            var entities = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    Code = "EMP001",
                    Name = "John Doe",
                    Email = "john@example.com",
                    Salary = 50000,
                    JoiningDate = DateTime.Now,
                    DepartmentId = 1,
                    IsActive = true
                },
                new Employee
                {
                    Id = 2,
                    Code = "EMP002",
                    Name = "Jane Smith",
                    Email = "jane@example.com",
                    Salary = 60000,
                    JoiningDate = DateTime.Now,
                    DepartmentId = 1,
                    IsActive = true
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(entities);

            // Act
            var result = (await _service.GetAllAsync()).ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(2, result[1].Id);
            Assert.Equal("EMP001", result[0].Code);
            Assert.Equal("EMP002", result[1].Code);

            _repositoryMock.Verify(
                x => x.GetAllAsync(),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnMappedEmployee_WhenFound()
        {
            // Arrange
            var entity = new Employee
            {
                Id = 10,
                Code = "EMP010",
                Name = "Test Employee",
                Email = "test@example.com",
                Salary = 55000,
                JoiningDate = DateTime.Now,
                DepartmentId = 1,
                IsActive = true
            };

            _repositoryMock
                .Setup(x => x.GetByIdAsync(10))
                .ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result!.Id);
            Assert.Equal("EMP010", result.Code);
            Assert.Equal("Test Employee", result.Name);

            _repositoryMock.Verify(
                x => x.GetByIdAsync(10),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.GetByIdAsync(999))
                .ReturnsAsync((Employee?)null);

            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            _repositoryMock.Verify(
                x => x.GetByIdAsync(999),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldMapDtoAndReturnRepositoryResult()
        {
            // Arrange
            var dto = new EmployeeDto
            {
                Id = 5,
                Code = "EMP005",
                Name = "Updated Employee",
                Email = "updated@example.com",
                Mobile = "9876543210",
                Salary = 65000,
                JoiningDate = DateTime.Now,
                DepartmentId = 1,
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now,
                UpdatedBy = "Admin",
                UpdatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Employee>()))
                .ReturnsAsync(true);

            // Act
            var result = await _service.UpdateAsync(dto);

            // Assert
            Assert.True(result);

            _repositoryMock.Verify(
                x => x.UpdateAsync(It.IsAny<Employee>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnRepositoryResult()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.DeleteAsync(10))
                .ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(10);

            // Assert
            Assert.True(result);

            _repositoryMock.Verify(
                x => x.DeleteAsync(10),
                Times.Once);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnMappedPagedResult()
        {
            // Arrange
            var repositoryResult = new PagedResultDto<Employee>
            {
                Data = new List<Employee>
                {
                    new Employee
                    {
                        Id = 1,
                        Code = "EMP001",
                        Name = "Employee 1",
                        Email = "emp1@example.com",
                        Salary = 50000,
                        JoiningDate = DateTime.Now,
                        DepartmentId = 1,
                        IsActive = true
                    },
                    new Employee
                    {
                        Id = 2,
                        Code = "EMP002",
                        Name = "Employee 2",
                        Email = "emp2@example.com",
                        Salary = 55000,
                        JoiningDate = DateTime.Now,
                        DepartmentId = 1,
                        IsActive = true
                    }
                },
                TotalRecords = 5
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    "EMP",
                    "Employee",
                    "emp@example.com",
                    true,
                    1,
                    1,
                    2))
                .ReturnsAsync(repositoryResult);

            // Act
            var result = await _service.GetAllPagedAsync(
                "EMP",
                "Employee",
                "emp@example.com",
                true,
                1,
                1,
                2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.TotalRecords);
            Assert.Equal(2, result.Data.Count());
            Assert.Equal("EMP001", result.Data.First().Code);

            _repositoryMock.Verify(
                x => x.GetAllPagedAsync(
                    "EMP",
                    "Employee",
                    "emp@example.com",
                    true,
                    1,
                    1,
                    2),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenUpdateFails()
        {
            // Arrange
            var dto = new EmployeeDto
            {
                Id = 999,
                Code = "EMP999",
                Name = "Non-existent Employee",
                Email = "nonexistent@example.com",
                Salary = 50000,
                JoiningDate = DateTime.Now,
                DepartmentId = 1,
                IsActive = true
            };

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Employee>()))
                .ReturnsAsync(false);

            // Act
            var result = await _service.UpdateAsync(dto);

            // Assert
            Assert.False(result);

            _repositoryMock.Verify(
                x => x.UpdateAsync(It.IsAny<Employee>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenDeleteFails()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.DeleteAsync(999))
                .ReturnsAsync(false);

            // Act
            var result = await _service.DeleteAsync(999);

            // Assert
            Assert.False(result);

            _repositoryMock.Verify(
                x => x.DeleteAsync(999),
                Times.Once);
        }
    }
}

