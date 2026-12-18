using System;
using System.Collections.Generic;

namespace Core.Domain.Entities;

public partial class RelatedFinding
{
    public Guid Finding1Id { get; set; }

    public Guid Finding2Id { get; set; }

    public string? Comment { get; set; }

    public virtual Finding Finding1 { get; set; } = null!;

    public virtual Finding Finding2 { get; set; } = null!;
}
