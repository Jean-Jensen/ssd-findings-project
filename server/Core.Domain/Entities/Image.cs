using System;
using System.Collections.Generic;

namespace Core.Domain.Entities;

public partial class Image
{
    public Guid ImageId { get; set; }

    public string Title { get; set; } = null!;

    public byte[] Image1 { get; set; } = null!;

    public virtual ICollection<Finding> Findings { get; set; } = new List<Finding>();
}
