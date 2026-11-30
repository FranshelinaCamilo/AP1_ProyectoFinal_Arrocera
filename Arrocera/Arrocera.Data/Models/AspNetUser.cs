using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class AspNetUser
{
    public string Id { get; set; } = null!;

    public string? UserName { get; set; }

    public string? NormalizedUserName { get; set; }

    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }

    public bool EmailConfirmed { get; set; }

    public string? PasswordHash { get; set; }

    public string? SecurityStamp { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool TwoFactorEnabled { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    public bool LockoutEnabled { get; set; }

    public int AccessFailedCount { get; set; }

    public bool Activo { get; set; }

    public string? AvatarUrl { get; set; }

    public string Cargo { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public virtual ICollection<AspNetUserClaim> AspNetUserClaims { get; set; } = new List<AspNetUserClaim>();

    public virtual ICollection<AspNetUserLogin> AspNetUserLogins { get; set; } = new List<AspNetUserLogin>();

    public virtual ICollection<AspNetUserPasskey> AspNetUserPasskeys { get; set; } = new List<AspNetUserPasskey>();

    public virtual ICollection<AspNetUserToken> AspNetUserTokens { get; set; } = new List<AspNetUserToken>();

    public virtual ICollection<PruebasLaboratorio> PruebasLaboratorios { get; set; } = new List<PruebasLaboratorio>();

    public virtual ICollection<TicketsPesaje> TicketsPesajes { get; set; } = new List<TicketsPesaje>();

    public virtual ICollection<AspNetRole> Roles { get; set; } = new List<AspNetRole>();
}
