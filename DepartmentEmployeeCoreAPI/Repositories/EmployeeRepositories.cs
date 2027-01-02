using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.Data;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DepartmentEmployeeCoreAPI.Repositories;

public class EmployeeRepositories : IEmployeeRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeRepositories(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> AddAsync(Employee employee)
    {
        var result = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Employee_Insert
                @Code,
                @Name,
                @Email,
                @Mobile,
                @Salary,
                @JoiningDate,
                @DepartmentId,
                @CreatedBy",
            new SqlParameter("@Code", employee.Code),
            new SqlParameter("@Name", employee.Name),
            new SqlParameter("@Email", employee.Email),
            new SqlParameter("@Mobile", (object?)employee.Mobile ?? DBNull.Value),
            new SqlParameter("@Salary", employee.Salary),
            new SqlParameter("@JoiningDate", employee.JoiningDate),
            new SqlParameter("@DepartmentId", employee.DepartmentId),
            new SqlParameter("@CreatedBy", employee.CreatedBy)
        );

        return result;
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Employee_Update
                @Id,
                @Code,
                @Name,
                @Email,
                @Mobile,
                @Salary,
                @JoiningDate,
                @DepartmentId,
                @IsActive,
                @UpdatedBy",
            new SqlParameter("@Id", employee.Id),
            new SqlParameter("@Code", employee.Code),
            new SqlParameter("@Name", employee.Name),
            new SqlParameter("@Email", employee.Email),
            new SqlParameter("@Mobile", (object?)employee.Mobile ?? DBNull.Value),
            new SqlParameter("@Salary", employee.Salary),
            new SqlParameter("@JoiningDate", employee.JoiningDate),
            new SqlParameter("@DepartmentId", employee.DepartmentId),
            new SqlParameter("@IsActive", employee.IsActive),
            new SqlParameter("@UpdatedBy", (object?)employee.UpdatedBy ?? DBNull.Value)
        );

        return affectedRows > 0;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        var employee = await _dbContext.Employees
            .FromSqlRaw(
                "EXEC sp_Employee_GetById @Id",
                new SqlParameter("@Id", id))
            .AsNoTracking()
            .ToListAsync();

        return employee.FirstOrDefault();
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _dbContext.Employees
            .FromSqlRaw("EXEC sp_Employee_GetAll")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employeeExists = await _dbContext.Employees
            .AsNoTracking()
            .AnyAsync(employee => employee.Id == id);

        if (!employeeExists)
        {
            return false;
        }

        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            "EXEC sp_Employee_Delete @Id",
            new SqlParameter("@Id", id));

        return true;
    }

    public async Task<PagedResultDto<Employee>> GetAllPagedAsync(
        string? code,
        string? name,
        string? email,
        bool? isActive,
        int? departmentId,
        int pageNumber,
        int pageSize)
    {
        using var connection = _dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "sp_Employee_GetPaged";
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(new SqlParameter("@Code", (object?)code ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@Name", (object?)name ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@Email", (object?)email ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@DepartmentId", (object?)departmentId ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@PageNumber", pageNumber));
        command.Parameters.Add(new SqlParameter("@PageSize", pageSize));

        using var reader = await command.ExecuteReaderAsync();

        var employees = new List<Employee>();

        int totalRecords = 0;

        while (await reader.ReadAsync())
        {
            employees.Add(new Employee
            {
                Id = reader.GetInt32(0),
                Code = reader.GetString(1),
                Name = reader.GetString(2),
                Email = reader.GetString(3),
                Mobile = reader.IsDBNull(4) ? null : reader.GetString(4),
                Salary = reader.GetDecimal(5),
                JoiningDate = reader.GetDateTime(6),
                DepartmentId = reader.GetInt32(7),
                IsActive = reader.GetBoolean(9),
                CreatedBy = reader.GetString(10),
                CreatedDate = reader.GetDateTime(11),
                UpdatedBy = reader.IsDBNull(12) ? null : reader.GetString(12),
                UpdatedDate = reader.IsDBNull(13) ? null : reader.GetDateTime(13)
            });

            totalRecords = reader.GetInt32(14);
        }

        return new PagedResultDto<Employee>
        {
            Data = employees,
            TotalRecords = totalRecords
        };
    }
}