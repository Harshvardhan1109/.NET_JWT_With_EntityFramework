using System;
using System.Collections.Generic;

namespace EntityFramework_with_JWT.Models;

public partial class User
{
    public string Id { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public long MobileNo { get; set; }

    public string? Gender { get; set; }

    public DateTime? Dob { get; set; }

    public string? Token { get; set; }

    public string? RefreshToken { get; set; }

    public int? RoleId { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? Password { get; set; }

    public virtual Role? Role { get; set; }
}
