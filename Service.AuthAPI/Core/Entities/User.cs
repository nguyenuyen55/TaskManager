using Service.AuthAPI.Core.Enum;
using System;
using System.Collections.Generic;

namespace Service.AuthAPI.Core.Entities;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string PasswordSalt { get; set; } = null!;

    public string Title { get; set; }

    public UserStatusEnum Status { get; set; }

    public RoleEnum Role { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public bool Deleted { get; set; }

    public void HideSecretInformation()
    {
        Password = null;
        PasswordSalt = null;
    }
}
