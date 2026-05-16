using HiService.Domain.Common;

namespace HiService.Domain.Users;

public sealed class User : Entity
{
    private User() { }

    public User(string subjectId, string displayName, string organisationId)
    {
        SubjectId = subjectId;
        DisplayName = displayName;
        OrganisationId = organisationId;
    }

    public string SubjectId { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string OrganisationId { get; private set; } = string.Empty;
    public string Role { get; private set; } = "HIService.User";
}
