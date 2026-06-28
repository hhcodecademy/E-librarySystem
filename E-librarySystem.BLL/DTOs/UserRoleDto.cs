namespace E_librarySystem.BLL.DTOs
{
    public class UserRoleDto
    {
        public string Id { get; set; }
        public List<string> Roles { get; set; }
        public IList<string> SelectedRoles { get; set; }
    }
}
