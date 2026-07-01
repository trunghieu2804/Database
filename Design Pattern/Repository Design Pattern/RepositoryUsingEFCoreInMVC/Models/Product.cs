namespace RepositoryUsingEFCoreInMVC.Models;

public class Product : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
}
