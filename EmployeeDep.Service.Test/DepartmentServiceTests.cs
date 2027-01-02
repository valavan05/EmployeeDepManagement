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
    public class DepartmentServiceTests
    {
        public DepartmentServiceTests()
        {
            _repositoryMock = new Mock<IDepartmentRepository>();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAutoMapper(cfg => cfg.AddProfile<DepartmentProfile>());
            var serviceProvider = services.BuildServiceProvider();
            _mapper = serviceProvider.GetRequiredService<IMapper>();

            _service = new DepartmentService(
                _repositoryMock.Object,
                _mapper);
        }

        private readonly Mock<IDepartmentRepository> _repositoryMock;
        private readonly IMapper _mapper;
        private readonly DepartmentService _service;

        [Fact]
        public async Task AddAsync_ShouldMapDtoAndReturnRepositoryId()
        {
            // Arrange
            var dto = new DepartmentDto
            {
                Code = "DEPT01",
                Name = "Engineering",
                Description = "Engineering Department",
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Department>()))
                .ReturnsAsync(101);

            // Act
            var result = await _service.AddAsync(dto);

            // Assert
            Assert.Equal(101, result);

            _repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Department>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedDepartments()
        {
            // Arrange
            var entities = new List<Department>
            {
                new Department
                {
                    Id = 1,
                    Code = "DEPT01",
                    Name = "Engineering",
                    Description = "Engineering Department",
                    IsActive = true,
                    CreatedBy = "Admin",
                    CreatedDate = DateTime.Now
                },
                new Department
                {
                    Id = 2,
                    Code = "DEPT02",
                    Name = "Human Resources",
                    Description = "HR Department",
                    IsActive = true,
                    CreatedBy = "Admin",
                    CreatedDate = DateTime.Now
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
            Assert.Equal("DEPT01", result[0].Code);
            Assert.Equal("DEPT02", result[1].Code);
            Assert.Equal("Engineering", result[0].Name);
            Assert.Equal("Human Resources", result[1].Name);

            _repositoryMock.Verify(
                x => x.GetAllAsync(),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnMappedDepartment_WhenFound()
        {
            // Arrange
            var entity = new Department
            {
                Id = 5,
                Code = "DEPT05",
                Name = "Finance",
                Description = "Finance Department",
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.GetByIdAsync(5))
                .ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(5);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result!.Id);
            Assert.Equal("DEPT05", result.Code);
            Assert.Equal("Finance", result.Name);
            Assert.Equal("Finance Department", result.Description);

            _repositoryMock.Verify(
                x => x.GetByIdAsync(5),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.GetByIdAsync(999))
                .ReturnsAsync((Department?)null);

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
            var dto = new DepartmentDto
            {
                Id = 3,
                Code = "DEPT03",
                Name = "Marketing",
                Description = "Marketing Department",
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now,
                UpdatedBy = "Admin",
                UpdatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Department>()))
                .ReturnsAsync(true);

            // Act
            var result = await _service.UpdateAsync(dto);

            // Assert
            Assert.True(result);

            _repositoryMock.Verify(
                x => x.UpdateAsync(It.IsAny<Department>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnRepositoryResult()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.DeleteAsync(5))
                .ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(5);

            // Assert
            Assert.True(result);

            _repositoryMock.Verify(
                x => x.DeleteAsync(5),
                Times.Once);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnMappedPagedResult()
        {
            // Arrange
            var repositoryResult = new PagedResultDto<Department>
            {
                Data = new List<Department>
                {
                    new Department
                    {
                        Id = 1,
                        Code = "DEPT01",
                        Name = "Department 1",
                        Description = "Description 1",
                        IsActive = true,
                        CreatedBy = "Admin",
                        CreatedDate = DateTime.Now
                    },
                    new Department
                    {
                        Id = 2,
                        Code = "DEPT02",
                        Name = "Department 2",
                        Description = "Description 2",
                        IsActive = true,
                        CreatedBy = "Admin",
                        CreatedDate = DateTime.Now
                    }
                },
                TotalRecords = 5
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    "DEPT",
                    "Department",
                    true,
                    1,
                    2))
                .ReturnsAsync(repositoryResult);

            // Act
            var result = await _service.GetAllPagedAsync(
                "DEPT",
                "Department",
                true,
                1,
                2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.TotalRecords);
            Assert.Equal(2, result.Data.Count());
            Assert.Equal("DEPT01", result.Data.First().Code);

            _repositoryMock.Verify(
                x => x.GetAllPagedAsync(
                    "DEPT",
                    "Department",
                    true,
                    1,
                    2),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenUpdateFails()
        {
            // Arrange
            var dto = new DepartmentDto
            {
                Id = 999,
                Code = "DEPT999",
                Name = "Non-existent Department",
                Description = "This department does not exist",
                IsActive = true,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Now
            };

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Department>()))
                .ReturnsAsync(false);

            // Act
            var result = await _service.UpdateAsync(dto);

            // Assert
            Assert.False(result);

            _repositoryMock.Verify(
                x => x.UpdateAsync(It.IsAny<Department>()),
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

