using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.Controllers;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeDep.Controller.Test;

/// <summary>
/// Unit tests for EmployeeController using xUnit and Moq
/// Tests all HTTP endpoints and response handling
/// </summary>
public class EmployeeControllerTests
{
    private readonly Mock<IEmployeeService> _mockEmployeeService;
    private readonly EmployeeController _controller;

    public EmployeeControllerTests()
    {
        _mockEmployeeService = new Mock<IEmployeeService>();
        _controller = new EmployeeController(_mockEmployeeService.Object);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ShouldReturnOkResult_WithAllEmployees()
    {
        // Arrange
        var employees = new List<EmployeeDto>
        {
            new EmployeeDto { Id = 1, Code = "EMP001", Name = "John Smith", Email = "john@example.com" },
            new EmployeeDto { Id = 2, Code = "EMP002", Name = "Jane Doe", Email = "jane@example.com" }
        };

        _mockEmployeeService
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(employees);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<EmployeeDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee records retrieved successfully", response.Message);
        Assert.Equal(2, response.TotalRecords);
        Assert.Equal(2, response.Data.Count());

        _mockEmployeeService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoEmployeesExist()
    {
        // Arrange
        var employees = new List<EmployeeDto>();

        _mockEmployeeService
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(employees);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<EmployeeDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(0, response.TotalRecords);
    }

    [Fact]
    public async Task GetAll_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _mockEmployeeService
            .Setup(s => s.GetAllAsync())
            .ThrowsAsync(new Exception("Database connection failed"));

        // Act
        var result = await _controller.GetAll();

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error retrieving employee records", response.Message);
        Assert.NotNull(response.Error);
        Assert.Equal("500", response.Error.Code);
        Assert.Equal("Database connection failed", response.Error.Details);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_ShouldReturnOkResult_WhenEmployeeExists()
    {
        // Arrange
        var employeeId = 1;
        var employee = new EmployeeDto
        {
            Id = employeeId,
            Code = "EMP001",
            Name = "John Smith",
            Email = "john@example.com",
            Salary = 75000,
            IsActive = true
        };

        _mockEmployeeService
            .Setup(s => s.GetByIdAsync(employeeId))
            .ReturnsAsync(employee);

        // Act
        var result = await _controller.GetById(employeeId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<EmployeeDto>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee record retrieved successfully", response.Message);
        Assert.NotNull(response.Data);
        Assert.Equal(employeeId, response.Data.Id);
        Assert.Equal("John Smith", response.Data.Name);

        _mockEmployeeService.Verify(s => s.GetByIdAsync(employeeId), Times.Once);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
    {
        // Arrange
        var employeeId = 999;

        _mockEmployeeService
            .Setup(s => s.GetByIdAsync(employeeId))
            .ReturnsAsync((EmployeeDto?)null);

        // Act
        var result = await _controller.GetById(employeeId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Employee record not found", response.Message);
    }

    [Fact]
    public async Task GetById_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var employeeId = 1;

        _mockEmployeeService
            .Setup(s => s.GetByIdAsync(employeeId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetById(employeeId);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error retrieving employee record", response.Message);
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ShouldReturnOkResult_WhenEmployeeIsCreatedSuccessfully()
    {
        // Arrange
        var employeeDto = new EmployeeDto
        {
            Code = "EMP003",
            Name = "Bob Johnson",
            Email = "bob@example.com",
            Salary = 65000,
            DepartmentId = 1,
            IsActive = true
        };

        var createdId = 3;

        _mockEmployeeService
            .Setup(s => s.AddAsync(employeeDto))
            .ReturnsAsync(createdId);

        // Act
        var result = await _controller.Create(employeeDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<int>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee record created successfully", response.Message);
        Assert.Equal(createdId, response.Data);

        _mockEmployeeService.Verify(s => s.AddAsync(employeeDto), Times.Once);
    }

    [Fact]
    public async Task Create_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var employeeDto = new EmployeeDto
        {
            Code = "EMP003",
            Name = "Bob Johnson"
        };

        _mockEmployeeService
            .Setup(s => s.AddAsync(employeeDto))
            .ThrowsAsync(new Exception("Validation error"));

        // Act
        var result = await _controller.Create(employeeDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error creating employee record", response.Message);
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ShouldReturnOkResult_WhenEmployeeIsUpdatedSuccessfully()
    {
        // Arrange
        var employeeId = 1;
        var employeeDto = new EmployeeDto
        {
            Id = employeeId,
            Code = "EMP001",
            Name = "John Smith Updated",
            Email = "john.updated@example.com",
            Salary = 80000
        };

        _mockEmployeeService
            .Setup(s => s.UpdateAsync(It.IsAny<EmployeeDto>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(employeeId, employeeDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee record updated successfully", response.Message);

        _mockEmployeeService.Verify(s => s.UpdateAsync(It.IsAny<EmployeeDto>()), Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
    {
        // Arrange
        var employeeId = 999;
        var employeeDto = new EmployeeDto { Id = employeeId, Name = "Test" };

        _mockEmployeeService
            .Setup(s => s.UpdateAsync(It.IsAny<EmployeeDto>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(employeeId, employeeDto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Employee record not found", response.Message);
    }

    [Fact]
    public async Task Update_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var employeeId = 1;
        var employeeDto = new EmployeeDto { Id = employeeId, Name = "Test" };

        _mockEmployeeService
            .Setup(s => s.UpdateAsync(It.IsAny<EmployeeDto>()))
            .ThrowsAsync(new Exception("Update failed"));

        // Act
        var result = await _controller.Update(employeeId, employeeDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error updating employee record", response.Message);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_ShouldReturnOkResult_WhenEmployeeIsDeletedSuccessfully()
    {
        // Arrange
        var employeeId = 1;

        _mockEmployeeService
            .Setup(s => s.DeleteAsync(employeeId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(employeeId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee record deleted successfully", response.Message);

        _mockEmployeeService.Verify(s => s.DeleteAsync(employeeId), Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
    {
        // Arrange
        var employeeId = 999;

        _mockEmployeeService
            .Setup(s => s.DeleteAsync(employeeId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(employeeId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Employee record not found", response.Message);
    }

    [Fact]
    public async Task Delete_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var employeeId = 1;

        _mockEmployeeService
            .Setup(s => s.DeleteAsync(employeeId))
            .ThrowsAsync(new Exception("Delete failed"));

        // Act
        var result = await _controller.Delete(employeeId);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Error deleting employee record", response.Message);
    }

    #endregion

    #region GetAllPaged Tests

    [Fact]
    public async Task GetAllPaged_ShouldReturnOkResult_WithPagedEmployees()
    {
        // Arrange
        var pagedResult = new PagedResultDto<EmployeeDto>
        {
            Data = new List<EmployeeDto>
            {
                new EmployeeDto { Id = 1, Code = "EMP001", Name = "John Smith" },
                new EmployeeDto { Id = 2, Code = "EMP002", Name = "Jane Doe" }
            },
            TotalRecords = 2
        };

        _mockEmployeeService
            .Setup(s => s.GetAllPagedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool?>(),
                It.IsAny<int?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllPaged(null, null, null, null, null, 1, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var response = Assert.IsType<ApiResponse<IEnumerable<EmployeeDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Employee records retrieved successfully", response.Message);
        Assert.Equal(2, response.TotalRecords);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnFilteredResults_WithFilterParameters()
    {
        // Arrange
        var pagedResult = new PagedResultDto<EmployeeDto>
        {
            Data = new List<EmployeeDto>
            {
                new EmployeeDto { Id = 1, Code = "EMP001", Name = "John Smith", IsActive = true }
            },
            TotalRecords = 1
        };

        _mockEmployeeService
            .Setup(s => s.GetAllPagedAsync(
                "EMP001",
                "John",
                "john@example.com",
                true,
                1,
                1,
                10))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAllPaged("EMP001", "John", "john@example.com", true, 1, 1, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<IEnumerable<EmployeeDto>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Single(response.Data);

        _mockEmployeeService.Verify(
            s => s.GetAllPagedAsync("EMP001", "John", "john@example.com", true, 1, 1, 10),
            Times.Once);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _mockEmployeeService
            .Setup(s => s.GetAllPagedAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool?>(),
                It.IsAny<int?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
            .ThrowsAsync(new Exception("Paging error"));

        // Act
        var result = await _controller.GetAllPaged(null, null, null, null, null, 1, 10);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);

        var response = Assert.IsType<ApiResponse<string>>(statusCodeResult.Value);
        Assert.False(response.Success);
    }

    #endregion
}
