using E_librarySystem.BLL.DTOs;
using E_librarySystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace E_librarySystem.BLL.Services.Implementations;

using E_librarySystem.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http;
using System.Text.Json;

public class AccountService : IAccountService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _memoryCache;

    public AccountService(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<IdentityUser> signInManager,
        HttpClient httpClient,
        IMemoryCache memoryCache)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _httpClient = httpClient;
        _memoryCache = memoryCache;
    }

    public async Task<bool> AddRoleAsync(string role)
    {
        if (await _roleManager.RoleExistsAsync(role))
            return false;

        var result = await _roleManager.CreateAsync(new IdentityRole(role));
        return result.Succeeded;
    }

    public async Task<string> AddUser(string email)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser != null)
            return existingUser.Id;

        var username = email.Split('@')[0];

        var user = new IdentityUser
        {
            UserName = username,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, "Salam123!");

        return result.Succeeded ? user.Id : string.Empty;
    }

    public async Task<bool> AssignRoles(string id, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return false;

        var result = await _userManager.AddToRolesAsync(user, roles);

        return result.Succeeded;
    }

    public async Task<bool> DeleteRoleAsync(string role)
    {
        var existingRole = await _roleManager.FindByNameAsync(role);

        if (existingRole == null)
            return false;

        var result = await _roleManager.DeleteAsync(existingRole);

        return result.Succeeded;
    }

    public async Task<bool> DeleteRoles(string id, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return false;

        var result = await _userManager.RemoveFromRolesAsync(user, roles);

        return result.Succeeded;
    }

    public async Task<bool> UpdateUserRolesAsync(string userId, List<string> selectedRoles)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        // Mövcud rolları al
        var currentRoles = await _userManager.GetRolesAsync(user);

        // Köhnə rolları sil
        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

        if (!removeResult.Succeeded)
            return false;

        // Yeni rolları əlavə et
        var addResult = await _userManager.AddToRolesAsync(user, selectedRoles);

        return addResult.Succeeded;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return false;

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded;
    }

    public async Task<List<RoleDto>> GetRolesAsync()
    {
        var dbRoles = await _roleManager.Roles.Select(x => new RoleDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToListAsync();

        return dbRoles;
    }

    public async Task<IList<string>> GetRolesByUserIdAsync(string userId)
    {
        var user=await _userManager.FindByIdAsync(userId);
        var userRoles =await  _userManager.GetRolesAsync(user);
        return userRoles;
    }

    public async Task<UserDto> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<UserDto> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<UserDto> GetUserByNameAsync(string username)
    {
        var user = await _userManager.FindByNameAsync(username);

        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<List<UserDto>> GetUserByRoleAsync(string role)
    {
        var users = await _userManager.GetUsersInRoleAsync(role);

        return users.Select(user => new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        }).ToList();
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        return await _userManager.Users
            .Select(user => new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email
            })
            .ToListAsync();
    }

    public async Task<bool> UpdateRoleAsync(string role)
    {
        var existingRole = await _roleManager.FindByNameAsync(role);

        if (existingRole == null)
            return false;

        existingRole.Name = role;
        existingRole.NormalizedName = role.ToUpper();

        var result = await _roleManager.UpdateAsync(existingRole);

        return result.Succeeded;
    }

    public async Task<bool> LogInAsync(LogInDto logInDto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            logInDto.UserName,
            logInDto.Password,
            logInDto.RememberMe,
            lockoutOnFailure: false);

        return result.Succeeded;
    }

    public async Task<List<ExternalUserDto>> GetExternalUsersAsync()
    {
        const string key = "ExternalUserList";

        if (!_memoryCache.TryGetValue(key, out List<ExternalUserDto> users))
        {
            var response = await _httpClient.GetAsync("https://dummyjson.com/users");

            if (!response.IsSuccessStatusCode)
                return new List<ExternalUserDto>();

            var json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ExternalUserResponseDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            users = result?.Users ?? new List<ExternalUserDto>();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Priority = CacheItemPriority.High
            };

            _memoryCache.Set(key, users, cacheOptions);
        }

        return users;
    }
}
