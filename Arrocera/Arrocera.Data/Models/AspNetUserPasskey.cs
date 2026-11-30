using System;
using System.Collections.Generic;

namespace Arrocera.Data.Models;

public partial class AspNetUserPasskey
{
    public byte[] CredentialId { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string Data { get; set; } = null!;

    public virtual AspNetUser User { get; set; } = null!;
}
