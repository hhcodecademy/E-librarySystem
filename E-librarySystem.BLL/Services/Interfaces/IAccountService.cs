using E_librarySystem.BLL.DTOs;

namespace E_librarySystem.BLL.Services.Interfaces;

public interface IAccountService
{
    Task<bool>LogInAsync(LogInDto logInDto);
    Task<string> AddUser( string email);

    Task<List<UserDto>> GetUsersAsync();
    Task<List<ExternalUserDto>> GetExternalUsersAsync();
    Task<UserDto> GetUserByEmailAsync( string email );
    Task<UserDto> GetUserByIdAsync(string id);
    Task<UserDto> GetUserByNameAsync(string username);
    Task<List<UserDto>> GetUserByRoleAsync(string role);
    Task<bool>AssignRoles(string id, List<string> roles);
    Task<bool>DeleteRoles(string id, List<string> roles);
    Task<bool> UpdateUserRolesAsync(string userId, List<string> selectedRoles);

    Task<bool> DeleteUserAsync(string id);

    Task<bool> AddRoleAsync(string role);
    Task<bool> UpdateRoleAsync(string role);
    Task<bool> DeleteRoleAsync(string role);
    Task<List<RoleDto>> GetRolesAsync();
    Task<IList<string>> GetRolesByUserIdAsync(string userId);


}
