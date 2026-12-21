using Domain.Enums;

namespace Domain.Constants;

public static class Roles
{
    /// <summary>Строки для [Authorize(Roles = ...)].</summary>
    public const string AdminOnly = nameof(UserRole.Admin);
}
