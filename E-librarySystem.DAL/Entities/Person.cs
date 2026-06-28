namespace E_librarySystem.DAL.Entities;

public abstract class Person : BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public DateOnly DateofBirth { get; set; }
    public string Address { get; set; }
}
