using Microsoft.EntityFrameworkCore;
using RepositoryUsingEFCoreInMVC.GenericRepository;
using RepositoryUsingEFCoreInMVC.Models;

namespace RepositoryUsingEFCoreInMVC.Repository;

public class EmployeeRepository : GenericRepository<Employee, int>, IEmployeeRepository
{
    public EmployeeRepository(DbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Employee>> GetEmployeesByGenderAsync(string Gender)
    {
        return await _dbSet.Where(emp => emp.Gender == Gender).ToListAsync();
    }
    public async Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string Dept)
    {
        return await _dbSet.Where(emp => emp.Dept == Dept).ToListAsync();
    }
}