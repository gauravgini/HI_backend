using HiService.Domain.Common;

namespace HiService.Domain.Organisations;

public sealed class Organisation : Entity
{
    private Organisation() { }

    public Organisation(string hpio, string name)
    {
        Hpio = hpio;
        Name = name;
    }

    public string Hpio { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
}
