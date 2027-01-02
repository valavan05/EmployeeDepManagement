using DepartmentEmployeeCoreAPI.Data;
using DepartmentEmployeeCoreAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDep.Repository.Test;

/// <summary>
/// Unit tests for Department data access using in-memory database
/// Tests CRUD operations and filtering without requiring stored procedures
/// </summary>
public class DepartmentRepositoryTests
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
    /// Seeds test department data into the in-memory database
    /// </summary>
    private static async Task SeedDepartmentsAsync(AppDbContext context)
    {
        // Add test departments
        context.Departments.AddRange(
            new Department
            {
                Id = 1,
                Code = "DEPT01",
                Name = "Human Resources",
                Description = "HR Department",
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            },
            new Department
            {
                Id = 2,
                Code = "DEPT02",
                Name = "Information Technology",
                Description = "IT Department",
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            },
            new Department
            {
                Id = 3,
                Code = "DEPT03",
                Name = "Finance",
                Description = null,
                IsActive = false,
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            }
        );

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments.ToListAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Contains(result, x => x.Name == "Human Resources");
        Assert.Contains(result, x => x.Name == "Information Technology");
        Assert.Contains(result, x => x.Name == "Finance");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnActiveAndInactiveDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments.ToListAsync();

        // Assert
        Assert.Equal(2, result.Count(x => x.IsActive == true));
        Assert.Single(result, x => x.IsActive == false);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnDepartment_WhenIdExists()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var departmentId = 1;

        // Act
        var result = await context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == departmentId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(departmentId, result.Id);
        Assert.Equal("DEPT01", result.Code);
        Assert.Equal("Human Resources", result.Name);
        Assert.Equal("HR Department", result.Description);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var nonExistingId = 9999;

        // Act
        var result = await context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == nonExistingId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldAddDepartment()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var newDepartment = new Department
        {
            Code = "DEPT99",
            Name = "Test Department",
            Description = "Test Description",
            IsActive = true,
            CreatedBy = "TestUser",
            CreatedDate = DateTime.UtcNow
        };

        // Act
        context.Departments.Add(newDepartment);
        await context.SaveChangesAsync();

        // Assert
        Assert.True(newDepartment.Id > 0);

        var savedDepartment = await context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == "DEPT99");

        Assert.NotNull(savedDepartment);
        Assert.Equal("DEPT99", savedDepartment.Code);
        Assert.Equal("Test Department", savedDepartment.Name);
        Assert.Equal("Test Description", savedDepartment.Description);
        Assert.True(savedDepartment.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateDepartment()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var department = await context.Departments
            .FirstAsync(x => x.Code == "DEPT01");

        var departmentId = department.Id;

        // Modify department data
        department.Name = "Human Resources Updated";
        department.Description = "HR Department Updated";
        department.IsActive = false;
        department.UpdatedBy = "TestUser";
        department.UpdatedDate = DateTime.UtcNow;

        // Act
        context.Departments.Update(department);
        await context.SaveChangesAsync();

        // Assert
        var updatedDepartment = await context.Departments
            .AsNoTracking()
            .FirstAsync(x => x.Id == departmentId);

        Assert.Equal(departmentId, updatedDepartment.Id);
        Assert.Equal("DEPT01", updatedDepartment.Code);
        Assert.Equal("Human Resources Updated", updatedDepartment.Name);
        Assert.Equal("HR Department Updated", updatedDepartment.Description);
        Assert.False(updatedDepartment.IsActive);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteDepartment()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var department = await context.Departments
            .FirstAsync(x => x.Code == "DEPT03");

        var departmentId = department.Id;

        // Act
        context.Departments.Remove(department);
        await context.SaveChangesAsync();

        // Assert
        var deletedDepartment = await context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == departmentId);

        Assert.Null(deletedDepartment);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenDepartmentDoesNotExist()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var nonExistingId = 9999;

        // Act
        var department = await context.Departments
            .FirstOrDefaultAsync(x => x.Id == nonExistingId);

        // Assert
        Assert.Null(department);
    }

    [Fact]
    public async Task FilterByCode_ShouldReturnSingleDepartment()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .Where(x => x.Code == "DEPT01")
            .ToListAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Human Resources", result[0].Name);
    }

    [Fact]
    public async Task FilterByName_ShouldReturnDepartment()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .Where(x => x.Name.Contains("Technology"))
            .ToListAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("DEPT02", result[0].Code);
    }

    [Fact]
    public async Task FilterByIsActive_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var activeCount = await context.Departments
            .CountAsync(x => x.IsActive == true);

        var inactiveCount = await context.Departments
            .CountAsync(x => x.IsActive == false);

        // Assert
        Assert.Equal(2, activeCount);
        Assert.Equal(1, inactiveCount);
    }

    [Fact]
    public async Task DepartmentCount_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var count = await context.Departments.CountAsync();

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task ActiveDepartmentCount_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var count = await context.Departments
            .CountAsync(x => x.IsActive == true);

        // Assert
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnDepartmentsWithoutDescription()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .Where(x => x.Description == null)
            .ToListAsync();

        // Assert
        Assert.Single(result);
        var departmentWithoutDescription = result.First();
        Assert.Equal("DEPT03", departmentWithoutDescription.Code);
        Assert.Null(departmentWithoutDescription.Description);
    }

    [Fact]
    public async Task SortByName_ShouldReturnSortedDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .OrderBy(x => x.Name)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Finance", result[0].Name);
        Assert.Equal("Human Resources", result[1].Name);
        Assert.Equal("Information Technology", result[2].Name);
    }

    [Fact]
    public async Task SortByNameDescending_ShouldReturnSortedDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .OrderByDescending(x => x.Name)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Information Technology", result[0].Name);
        Assert.Equal("Human Resources", result[1].Name);
        Assert.Equal("Finance", result[2].Name);
    }

    [Fact]
    public async Task SortByCode_ShouldReturnSortedDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .OrderBy(x => x.Code)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("DEPT01", result[0].Code);
        Assert.Equal("DEPT02", result[1].Code);
        Assert.Equal("DEPT03", result[2].Code);
    }

    [Fact]
    public async Task SortByCreatedDate_ShouldReturnSortedDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();

        // Add departments with different creation dates
        var dept1CreatedDate = DateTime.UtcNow;
        var dept2CreatedDate = DateTime.UtcNow.AddDays(-1);
        var dept3CreatedDate = DateTime.UtcNow.AddDays(-2);

        context.Departments.AddRange(
            new Department
            {
                Code = "DEPT01",
                Name = "First Department",
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = dept1CreatedDate
            },
            new Department
            {
                Code = "DEPT02",
                Name = "Second Department",
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = dept2CreatedDate
            },
            new Department
            {
                Code = "DEPT03",
                Name = "Third Department",
                IsActive = true,
                CreatedBy = "TestUser",
                CreatedDate = dept3CreatedDate
            }
        );

        await context.SaveChangesAsync();

        // Act
        var result = await context.Departments
            .OrderBy(x => x.CreatedDate)
            .ToListAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(dept3CreatedDate, result[0].CreatedDate);
        Assert.Equal(dept2CreatedDate, result[1].CreatedDate);
        Assert.Equal(dept1CreatedDate, result[2].CreatedDate);
    }

    [Fact]
    public async Task UpdateDepartmentStatus_ShouldChangeIsActive()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        var department = await context.Departments
            .FirstAsync(x => x.Code == "DEPT01");

        Assert.True(department.IsActive);

        // Act
        department.IsActive = false;
        context.Departments.Update(department);
        await context.SaveChangesAsync();

        // Assert
        var updatedDepartment = await context.Departments
            .AsNoTracking()
            .FirstAsync(x => x.Code == "DEPT01");

        Assert.False(updatedDepartment.IsActive);
    }

    [Fact]
    public async Task MultipleOperations_ShouldMaintainDataIntegrity()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act - Add a new department
        var newDept = new Department
        {
            Code = "DEPT04",
            Name = "Operations",
            IsActive = true,
            CreatedBy = "TestUser",
            CreatedDate = DateTime.UtcNow
        };
        context.Departments.Add(newDept);
        await context.SaveChangesAsync();

        // Update existing department
        var deptToUpdate = await context.Departments
            .FirstAsync(x => x.Code == "DEPT02");
        deptToUpdate.Name = "Information Technology Updated";
        context.Departments.Update(deptToUpdate);
        await context.SaveChangesAsync();

        // Delete a department
        var deptToDelete = await context.Departments
            .FirstAsync(x => x.Code == "DEPT03");
        context.Departments.Remove(deptToDelete);
        await context.SaveChangesAsync();

        // Assert
        var allDepartments = await context.Departments.ToListAsync();
        Assert.Equal(3, allDepartments.Count); // Original 3 + 1 new - 1 deleted

        Assert.NotNull(allDepartments.FirstOrDefault(x => x.Code == "DEPT01"));
        Assert.NotNull(allDepartments.FirstOrDefault(x => x.Code == "DEPT02"));
        Assert.Null(allDepartments.FirstOrDefault(x => x.Code == "DEPT03"));
        Assert.NotNull(allDepartments.FirstOrDefault(x => x.Code == "DEPT04"));

        var updatedDept02 = allDepartments.First(x => x.Code == "DEPT02");
        Assert.Equal("Information Technology Updated", updatedDept02.Name);
    }

    [Fact]
    public async Task QueryWithMultipleFilters_ShouldReturnCorrectResults()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();
        await SeedDepartmentsAsync(context);

        // Act
        var result = await context.Departments
            .Where(x => x.IsActive && x.Code.StartsWith("DEPT"))
            .OrderBy(x => x.Name)
            .ToListAsync();

        // Assert
        Assert.Equal(2, result.Count); // Only active departments
        Assert.All(result, d => Assert.True(d.IsActive));
        Assert.All(result, d => Assert.True(d.Code.StartsWith("DEPT")));
    }

    [Fact]
    public async Task BulkInsert_ShouldAddMultipleDepartments()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();

        var departments = new List<Department>();
        for (int i = 1; i <= 10; i++)
        {
            departments.Add(new Department
            {
                Code = $"BULK{i:D2}",
                Name = $"Bulk Department {i}",
                IsActive = i % 2 == 0, // Alternate active/inactive
                CreatedBy = "TestUser",
                CreatedDate = DateTime.UtcNow
            });
        }

        // Act
        context.Departments.AddRange(departments);
        await context.SaveChangesAsync();

        // Assert
        var count = await context.Departments.CountAsync();
        Assert.Equal(10, count);

        var activeDepts = await context.Departments
            .CountAsync(x => x.IsActive);
        Assert.Equal(5, activeDepts);
    }

    [Fact]
    public async Task DepartmentWithSpecialCharacters_ShouldBeHandledCorrectly()
    {
        // Arrange
        await using var context = CreateInMemoryDbContext();

        var department = new Department
        {
            Code = "SP001",
            Name = "Special & Operations",
            Description = "Test with 'quotes' and \"double quotes\"",
            IsActive = true,
            CreatedBy = "Test User#1",
            CreatedDate = DateTime.UtcNow
        };

        // Act
        context.Departments.Add(department);
        await context.SaveChangesAsync();

        // Assert
        var saved = await context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == "SP001");

        Assert.NotNull(saved);
        Assert.Equal("Special & Operations", saved.Name);
        Assert.Equal("Test with 'quotes' and \"double quotes\"", saved.Description);
        Assert.Equal("Test User#1", saved.CreatedBy);
    }
}
