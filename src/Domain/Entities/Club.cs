using Domain.Common;

namespace Domain.Entities;

public record Club : EntityBase
{
    public string Name { get; set; } = null!;

    public string Introduction { get; set; } = null!;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
