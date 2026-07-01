using RepositoryUsingEFCoreInMVC.GenericRepository;
using RepositoryUsingEFCoreInMVC.Models;

namespace RepositoryUsingEFCoreInMVC.Repository;

public interface IEmployeeRepository : IGenericRepository<Employee, int>
{
    //Here, you need to define the operations which are specific to Employee Entity
    Task<IEnumerable<Employee>> GetEmployeesByGenderAsync(string Gender);
    Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string Dept);
}