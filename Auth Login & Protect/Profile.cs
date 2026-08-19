using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Auth_Login___Protect;

public partial class Profile 
{
    public string Id { get; set; }

    public string UserId { get; set; } = Guid.NewGuid().ToString();

    public string? firstName { get; set; }

    public string? lastName { get; set; }

    public string? address { get; set; }

    public decimal? Salary { get; set; }

    public ApplicationUser User { get; set; }

    }
