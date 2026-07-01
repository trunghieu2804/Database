using RepositoryUsingEFCoreInMVC.Models;

namespace RepositoryUsingEFCoreInMVC.Repository;

public interface IEmployeeRepository_BK
{
    IEnumerable<Employee> GetAll();
    Employee GetById(int EmployeeID);
    void Insert(Employee employee);
    void Update(Employee employee);
    void Delete(int EmployeeID);
    void Save();
}
