using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class User : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string PasswordSalt { get; set; }

    public required UserRole Role { get; set; }

}
