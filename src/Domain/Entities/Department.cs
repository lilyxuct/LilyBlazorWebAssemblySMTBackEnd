using Domain.Common;

namespace Domain.Entities;

public record Department : EntityBase
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;
}
