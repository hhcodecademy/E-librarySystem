using AutoMapper;
using E_librarySystem.BLL.DTOs;
using E_librarySystem.BLL.Services.Interfaces;
using E_librarySystem.DAL.Entities;
using E_librarySystem.DAL.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace E_librarySystem.BLL.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly IAccountService _accountService;
    private readonly IGenericRepository<Employee> _repository;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _memoryCache;


    public EmployeeService(IGenericRepository<Employee> employeeRepository, IMapper mapper, IAccountService accountService, IMemoryCache memoryCache)
    {
        _repository = employeeRepository;
        _mapper = mapper;
        _accountService = accountService;
        _memoryCache = memoryCache;
    }

    public async Task AddAsync(EmployeeDto dto)
    {
        var entity = _mapper.Map<Employee>(dto);
        var userId = await _accountService.AddUser(dto.Email);
        entity.UserId =userId;
        await _repository.AddAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        const string key = "EmployeeList";

        if (!_memoryCache.TryGetValue(key, out List<Employee> employees))
        {
            employees = (await _repository.GetAllAsync()).ToList();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Priority= CacheItemPriority.High,
            };

            _memoryCache.Set(key, employees, cacheOptions);
        }

        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        var dto = _mapper.Map<EmployeeDto>(entity);
        return dto;
    }

    public async Task UpdateAsync(int id, EmployeeDto dto)
    {
        var entity = _mapper.Map<Employee>(dto);
        await _repository.UpdateAsync(id, entity);

    }
}
