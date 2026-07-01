namespace RepositoryUsingEFCoreInMVC.Models;

public class User : BaseEntity<Guid>
{
    public string Email { get; set; } = string.Empty;
}
