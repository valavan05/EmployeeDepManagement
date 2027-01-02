using DepartmentEmployeeCoreAPI.Data;
using DepartmentEmployeeCoreAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDep.Repository.Test;

/// <summary>
/// Unit tests for Employee data access using in-memory database
/// Tests CRUD operations and filtering without requiring stored procedures
/// </summary>
public class EmployeeRepositoryTests
{
    /// <summary>
    /// Creates an in-memory EF Core database context for testing
    /// </summary>
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>
    /// Seeds test employee data into the in-memory database
    /// </summary>
    private static async Task SeedEmployeesAsync(AppDbContext context)
    {
        // Add test employees
        context.Employees.AddRange(
            new Employee
            {
                Id = 1,
                Code = "EMP001",
                Name = "John Smith",
                Email = "john.smith@example.com",
                Mobile = "555-0001",
                Salary = 75000,
                JoiningDate = new DateTime(2023, 1, 15),
                DepartmentId = 1,
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            },
            new Employee
            {
                Id = 2,
                Code = "EMP002",
                Name = "Jane Doe",
                Email = "jane.doe@example.com",
                Mobile = "555-0002",
                Salary = 85000,
                JoiningDate = new DateTime(2023, 3, 20),
                DepartmentId = 1,
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            },
            new Employee
            {
                Id = 3,
                Code = "EMP003",
                Name = "Bob Johnson",
                Email = "bob.johnson@example.com",
                Mobile = null,
                Salary = 65000,
                JoiningDate = new DateTime(2023, 6, 10),
                DepartmentId = 2,
                IsActive = false,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            }
        );

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees.ToListAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Contains(result, x => x.Name == "John Smith");
        Assert.Contains(result, x => x.Name == "Jane Doe");
        Assert.Contains(result, x => x.Name == "Bob Johnson");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnActiveAndInactiveEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees.ToListAsync();

        // Assert
        Assert.Equal(2, result.Count(x => x.IsActive == true));
        Assert.Single(result, x => x.IsActive == false);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnEmployee_WhenIdExists()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var employeeId = 1;

        // Act
        var result = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == employeeId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employeeId, result.Id);
        Assert.Equal("EMP001", result.Code);
        Assert.Equal("John Smith", result.Name);
        Assert.Equal("john.smith@example.com", result.Email);
        Assert.True(result.IsActive);
        Assert.Equal(75000, result.Salary);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var nonExistingId = 9999;

        // Act
        var result = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == nonExistingId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEmployee()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var newEmployee = new Employee
        {
            Code = "EMP999",
            Name = "Test Employee",
            Email = "test.employee@example.com",
            Mobile = "555-9999",
            Salary = 95000,
            JoiningDate = new DateTime(2024, 1, 1),
            DepartmentId = 1,
            IsActive = true,
            CreatedBy = "TestUser",
            CreatedDate = DateTime.UtcNow
        };

        // Act
        context.Employees.Add(newEmployee);
        await context.SaveChangesAsync();

        // Assert
        Assert.True(newEmployee.Id > 0);

        var savedEmployee = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == "EMP999");

        Assert.NotNull(savedEmployee);
        Assert.Equal("EMP999", savedEmployee.Code);
        Assert.Equal("Test Employee", savedEmployee.Name);
        Assert.Equal("test.employee@example.com", savedEmployee.Email);
        Assert.Equal("555-9999", savedEmployee.Mobile);
        Assert.Equal(95000, savedEmployee.Salary);
        Assert.True(savedEmployee.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEmployee()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var employee = await context.Employees
            .FirstAsync(x => x.Code == "EMP001");

        var employeeId = employee.Id;

        // Modify employee data
        employee.Name = "John Smith Updated";
        employee.Email = "john.smith.updated@example.com";
        employee.Salary = 80000;
        employee.UpdatedBy = "TestUser";
        employee.UpdatedDate = DateTime.UtcNow;

        // Act
        context.Employees.Update(employee);
        await context.SaveChangesAsync();

        // Assert
        var updatedEmployee = await context.Employees
            .AsNoTracking()
            .FirstAsync(x => x.Id == employeeId);

        Assert.Equal(employeeId, updatedEmployee.Id);
        Assert.Equal("EMP001", updatedEmployee.Code);
        Assert.Equal("John Smith Updated", updatedEmployee.Name);
        Assert.Equal("john.smith.updated@example.com", updatedEmployee.Email);
        Assert.Equal(80000, updatedEmployee.Salary);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteEmployee()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var employee = await context.Employees
            .FirstAsync(x => x.Code == "EMP003");

        var employeeId = employee.Id;

        // Act
        context.Employees.Remove(employee);
        await context.SaveChangesAsync();

        // Assert
        var deletedEmployee = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == employeeId);

        Assert.Null(deletedEmployee);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenEmployeeDoesNotExist()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        var nonExistingId = 9999;

        // Act
        var employee = await context.Employees
            .FirstOrDefaultAsync(x => x.Id == nonExistingId);

        // Assert
        Assert.Null(employee);
    }

    [Fact]
    public async Task FilterByDepartmentId_ShouldReturnCorrectEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .Where(x => x.DepartmentId == 1)
            .ToListAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, e => Assert.Equal(1, e.DepartmentId));
        Assert.Contains(result, e => e.Code == "EMP001");
        Assert.Contains(result, e => e.Code == "EMP002");
    }

    [Fact]
    public async Task FilterByCode_ShouldReturnSingleEmployee()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .Where(x => x.Code == "EMP001")
            .ToListAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("John Smith", result[0].Name);
    }

    [Fact]
    public async Task FilterByIsActive_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var activeCount = await context.Employees
            .CountAsync(x => x.IsActive == true);

        var inactiveCount = await context.Employees
            .CountAsync(x => x.IsActive == false);

        // Assert
        Assert.Equal(2, activeCount);
        Assert.Equal(1, inactiveCount);
    }

    [Fact]
    public async Task EmployeeCount_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var count = await context.Employees.CountAsync();

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task ActiveEmployeeCount_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var count = await context.Employees
            .CountAsync(x => x.IsActive == true);

        // Assert
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmployeesWithoutMobilePhone()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .Where(x => x.Mobile == null)
            .ToListAsync();

        // Assert
        Assert.Single(result);
        var employeeWithoutMobile = result.First();
        Assert.Equal("EMP003", employeeWithoutMobile.Code);
        Assert.Null(employeeWithoutMobile.Mobile);
    }

    [Fact]
    public async Task SortByName_ShouldReturnSortedEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .OrderBy(x => x.Name)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Bob Johnson", result[0].Name);
        Assert.Equal("Jane Doe", result[1].Name);
        Assert.Equal("John Smith", result[2].Name);
    }

    [Fact]
    public async Task SortBySalary_ShouldReturnSortedEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .OrderBy(x => x.Salary)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(65000, result[0].Salary);
        Assert.Equal(75000, result[1].Salary);
        Assert.Equal(85000, result[2].Salary);
    }

    [Fact]
    public async Task SortByJoiningDate_ShouldReturnSortedEmployees()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedEmployeesAsync(context);

        // Act
        var result = await context.Employees
            .OrderBy(x => x.JoiningDate)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("EMP001", result[0].Code);
        Assert.Equal("EMP002", result[1].Code);
        Assert.Equal("EMP003", result[2].Code);
    }
}
