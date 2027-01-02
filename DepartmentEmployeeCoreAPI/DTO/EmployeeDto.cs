using System;

namespace DepartmentEmployeeCoreAPI.DTO;


public class EmployeeDto
{
public int Id { get; set; }
public string Code { get; set; }
public string Name { get; set; }
public string Email { get; set; }
public string? Mobile { get; set; }
public decimal Salary { get; set; }
public DateTime JoiningDate { get; set; }
public int DepartmentId { get; set; }
public string? DepartmentName { get; set; }
public bool IsActive { get; set; }
public string? CreatedBy { get; set; }
public DateTime CreatedDate { get; set; }
public string? UpdatedBy { get; set; }
public DateTime? UpdatedDate { get; set; }
}