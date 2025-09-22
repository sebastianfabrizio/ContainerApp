using System;
using System.Collections.Generic;

namespace ContainerApp.Entities;

public partial class Container
{
    public int ContainerId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Capacity { get; set; }

    public DateTime? CreatedDate { get; set; }
}
