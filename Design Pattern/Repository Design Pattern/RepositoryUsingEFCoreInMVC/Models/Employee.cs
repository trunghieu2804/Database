namespace RepositoryUsingEFCoreInMVC.Models;

public class Employee: BaseEntity<int>
{
    public string? Name { get; set; }

    public string? Gender { get; set; }

    public int? Salary { get; set; }

    public string? Dept { get; set; }
}
