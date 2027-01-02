using DepartmentEmployeeCoreAPI.Contracts;
using DepartmentEmployeeCoreAPI.Data;
using DepartmentEmployeeCoreAPI.DTO;
using DepartmentEmployeeCoreAPI.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DepartmentEmployeeCoreAPI.Repositories;

public class DepartmentRepositories : IDepartmentRepository
{
    private readonly AppDbContext _dbContext;

    public DepartmentRepositories(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> AddAsync(Department department)
    {
        var result = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Department_Insert
                @Code,
                @Name,
                @Description,
                @CreatedBy",
            new SqlParameter("@Code", department.Code),
            new SqlParameter("@Name", department.Name),
            new SqlParameter("@Description", (object?)department.Description ?? DBNull.Value),
            new SqlParameter("@CreatedBy", department.CreatedBy)
        );

        return result;
    }

    public async Task<bool> UpdateAsync(Department department)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Department_Update
                @Id,
                @Code,
                @Name,
                @Description,
                @IsActive,
                @UpdatedBy",
            new SqlParameter("@Id", department.Id),
            new SqlParameter("@Code", department.Code),
            new SqlParameter("@Name", department.Name),
            new SqlParameter("@Description", (object?)department.Description ?? DBNull.Value),
            new SqlParameter("@IsActive", department.IsActive),
            new SqlParameter("@UpdatedBy", (object?)department.UpdatedBy ?? DBNull.Value)
        );

        return affectedRows > 0;
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        var department = await _dbContext.Departments
            .FromSqlRaw(
                "EXEC sp_Department_GetById @Id",
                new SqlParameter("@Id", id))
            .AsNoTracking()
            .ToListAsync();

        return department.FirstOrDefault();
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _dbContext.Departments
            .FromSqlRaw("EXEC sp_Department_GetAll")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            "EXEC sp_Department_Delete @Id",
            new SqlParameter("@Id", id));

        return affectedRows > 0;
    }

    public async Task<PagedResultDto<Department>> GetAllPagedAsync(
        string? code,
        string? name,
        bool? isActive,
        int pageNumber,
        int pageSize)
    {
        using var connection = _dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "sp_Department_GetPaged";
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(new SqlParameter("@Code", (object?)code ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@Name", (object?)name ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@PageNumber", pageNumber));
        command.Parameters.Add(new SqlParameter("@PageSize", pageSize));

        using var reader = await command.ExecuteReaderAsync();

        var departments = new List<Department>();

        while (await reader.ReadAsync())
        {
            departments.Add(new Department
            {
                Id = reader.GetInt32(0),
                Code = reader.GetString(1),
                Name = reader.GetString(2),
                Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                IsActive = reader.GetBoolean(4),
                CreatedBy = reader.GetString(5),
                CreatedDate = reader.GetDateTime(6),
                UpdatedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
                UpdatedDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8)
            });
        }

        await reader.NextResultAsync();

        int totalRecords = 0;

        if (await reader.ReadAsync())
        {
            totalRecords = reader.GetInt32(0);
        }

        return new PagedResultDto<Department>
        {
            Data = departments,
            TotalRecords = totalRecords
        };
    }
}