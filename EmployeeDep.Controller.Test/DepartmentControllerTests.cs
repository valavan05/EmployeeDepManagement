using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.Controllers;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeDep.Controller.Test;

/// <summary>
/// Unit tests for DepartmentController using xUnit and Moq
/// Tests all HTTP endpoints and response handling
/// </summary>
public class DepartmentControllerTests
{
    private readonly Mock<IDepartmentService> _mockDepartmentService;
    private readonly DepartmentController _controller;

    public DepartmentControllerTests()
    {
        _mockDepartmentService = new Mock<IDepartmentService>();
        _controller = new DepartmentController(_mockDepartmentService.Object);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ShouldReturnOkResult_WithAllDepartments()
    {
        // Arrange
        var departments = new List<DepartmentDto>
        {
            new DepartmentDto { Id = 1, Code = "DEPT01", Name = "Human Resources" },
            new DepartmentDto { Id = 2, Code = "DEPT02", Name = "Information Technology" }
        };

        _mockDepartmentService
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(departments);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<DepartmentDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department records retrieved successfully", response.Message);
        Assert.Equal(2, response.TotalRecords);
        Assert.Equal(2, response.Data.Count());

        _mockDepartmentService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoDepartmentsExist()
    {
        // Arrange
        var departments = new List<DepartmentDto>();

        _mockDepartmentService
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(departments);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<DepartmentDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(0, response.TotalRecords);
    }

    [Fact]
    public async Task GetAll_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _mockDepartmentService
            .Setup(s => s.GetAllAsync())
            .ThrowsAsync(new Exception("Database connection failed"));

        // Act
        var result = await _controller.GetAll();

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error retrieving department records", response.Message);
        Assert.NotNull(response.Error);
        Assert.Equal("500", response.Error.Code);
        Assert.Equal("Database connection failed", response.Error.Details);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_ShouldReturnOkResult_WhenDepartmentExists()
    {
        // Arrange
        var departmentId = 1;
        var department = new DepartmentDto
        {
            Id = departmentId,
            Code = "DEPT01",
            Name = "Human Resources",
            Description = "HR Department",
            IsActive = true
        };

        _mockDepartmentService
            .Setup(s => s.GetByIdAsync(departmentId))
            .ReturnsAsync(department);

        // Act
        var result = await _controller.GetById(departmentId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<DepartmentDto>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department record retrieved successfully", response.Message);
        Assert.NotNull(response.Data);
        Assert.Equal(departmentId, response.Data.Id);
        Assert.Equal("Human Resources", response.Data.Name);

        _mockDepartmentService.Verify(s => s.GetByIdAsync(departmentId), Times.Once);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenDepartmentDoesNotExist()
    {
        // Arrange
        var departmentId = 999;

        _mockDepartmentService
            .Setup(s => s.GetByIdAsync(departmentId))
            .ReturnsAsync((DepartmentDto?)null);

        // Act
        var result = await _controller.GetById(departmentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Department record not found", response.Message);
    }

    [Fact]
    public async Task GetById_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var departmentId = 1;

        _mockDepartmentService
            .Setup(s => s.GetByIdAsync(departmentId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetById(departmentId);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error retrieving department record", response.Message);
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ShouldReturnOkResult_WhenDepartmentIsCreatedSuccessfully()
    {
        // Arrange
        var departmentDto = new DepartmentDto
        {
            Code = "DEPT03",
            Name = "Finance",
            Description = "Finance Department",
            IsActive = true
        };

        var createdId = 3;

        _mockDepartmentService
            .Setup(s => s.AddAsync(departmentDto))
            .ReturnsAsync(createdId);

        // Act
        var result = await _controller.Create(departmentDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<int>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department record created successfully", response.Message);
        Assert.Equal(createdId, response.Data);

        _mockDepartmentService.Verify(s => s.AddAsync(departmentDto), Times.Once);
    }

    [Fact]
    public async Task Create_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var departmentDto = new DepartmentDto
        {
            Code = "DEPT03",
            Name = "Finance"
        };

        _mockDepartmentService
            .Setup(s => s.AddAsync(departmentDto))
            .ThrowsAsync(new Exception("Validation error"));

        // Act
        var result = await _controller.Create(departmentDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error creating department record", response.Message);
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ShouldReturnOkResult_WhenDepartmentIsUpdatedSuccessfully()
    {
        // Arrange
        var departmentId = 1;
        var departmentDto = new DepartmentDto
        {
            Id = departmentId,
            Code = "DEPT01",
            Name = "Human Resources Updated",
            Description = "Updated HR Department",
            IsActive = true
        };

        _mockDepartmentService
            .Setup(s => s.UpdateAsync(It.IsAny<DepartmentDto>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(departmentId, departmentDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department record updated successfully", response.Message);

        _mockDepartmentService.Verify(s => s.UpdateAsync(It.IsAny<DepartmentDto>()), Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenDepartmentDoesNotExist()
    {
        // Arrange
        var departmentId = 999;
        var departmentDto = new DepartmentDto { Id = departmentId, Name = "Test" };

        _mockDepartmentService
            .Setup(s => s.UpdateAsync(It.IsAny<DepartmentDto>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(departmentId, departmentDto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Department record not found", response.Message);
    }

    [Fact]
    public async Task Update_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var departmentId = 1;
        var departmentDto = new DepartmentDto { Id = departmentId, Name = "Test" };

        _mockDepartmentService
            .Setup(s => s.UpdateAsync(It.IsAny<DepartmentDto>()))
            .ThrowsAsync(new Exception("Update failed"));

        // Act
        var result = await _controller.Update(departmentId, departmentDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error updating department record", response.Message);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_ShouldReturnOkResult_WhenDepartmentIsDeletedSuccessfully()
    {
        // Arrange
        var departmentId = 1;

        _mockDepartmentService
            .Setup(s => s.DeleteAsync(departmentId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(departmentId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department record deleted successfully", response.Message);

        _mockDepartmentService.Verify(s => s.DeleteAsync(departmentId), Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenDepartmentDoesNotExist()
    {
        // Arrange
        var departmentId = 999;

        _mockDepartmentService
            .Setup(s => s.DeleteAsync(departmentId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(departmentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Department record not found", response.Message);
    }

    [Fact]
    public async Task Delete_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var departmentId = 1;

        _mockDepartmentService
            .Setup(s => s.DeleteAsync(departmentId))
            .ThrowsAsync(new Exception("Delete failed"));

        // Act
        var result = await _controller.Delete(departmentId);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error deleting department record", response.Message);
    }

    #endregion

    #region GetAllPaged Tests

    [Fact]
    public async Task GetAllPaged_ShouldReturnOkResult_WithPagedDepartments()
    {
        // Arrange
        var pagedResult = new PagedResultDto<DepartmentDto>
        {
            Data = new List<DepartmentDto>
            {
                new DepartmentDto { Id = 1, Code = "DEPT01", Name = "Human Resources" },
                new DepartmentDto { Id = 2, Code = "DEPT02", Name = "Information Technology" }
            },
            TotalRecords = 2
        };

        _mockDepartmentService
            .Setup(s => s.GetAllPagedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllPaged(null, null, null, 1, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<DepartmentDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Department records retrieved successfully", response.Message);
        Assert.Equal(2, response.TotalRecords);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnFilteredResults_WithFilterParameters()
    {
        // Arrange
        var pagedResult = new PagedResultDto<DepartmentDto>
        {
            Data = new List<DepartmentDto>
            {
                new DepartmentDto { Id = 1, Code = "DEPT01", Name = "Human Resources", IsActive = true }
            },
            TotalRecords = 1
        };

        _mockDepartmentService
            .Setup(s => s.GetAllPagedAsync(
                "DEPT01",
                "Human",
                true,
                1,
                10))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllPaged("DEPT01", "Human", true, 1, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<IEnumerable<DepartmentDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Single(response.Data);

        _mockDepartmentService.Verify(
            s => s.GetAllPagedAsync("DEPT01", "Human", true, 1, 10),
            Times.Once);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnEmptyResult_WhenNoMatchingRecords()
    {
        // Arrange
        var pagedResult = new PagedResultDto<DepartmentDto>
        {
            Data = new List<DepartmentDto>(),
            TotalRecords = 0
        };

        _mockDepartmentService
            .Setup(s => s.GetAllPagedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllPaged("NONEXISTENT", null, null, 1, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<IEnumerable<DepartmentDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Empty(response.Data);
        Assert.Equal(0, response.TotalRecords);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _mockDepartmentService
            .Setup(s => s.GetAllPagedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ThrowsAsync(new Exception("Paging error"));

        // Act
        var result = await _controller.GetAllPaged(null, null, null, 1, 10);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
    }

    #endregion
}
