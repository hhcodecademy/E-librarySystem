using Microsoft.AspNetCore.Identity;

namespace E_librarySystem.DAL.Entities;

public class Employee : Person
{
    public decimal Salary { get; set; }
    public string Position { get; set; }
    public string UserId { get; set; }
    public IdentityUser User { get; set; }
}
