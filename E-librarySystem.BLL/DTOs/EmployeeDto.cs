using System.ComponentModel.DataAnnotations;

namespace E_librarySystem.BLL.DTOs;

public record EmployeeDto : BaseDto
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; }
    public decimal Salary { get; set; }
    public string Position { get; set; }
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }
}
