namespace wall_aca_backend.Utilities;

public static class RoleExtensions
{
    public static RoleFlags GetExpandedFlags(this RoleFlags baseRole)
    {
        return baseRole switch
        {
            RoleFlags.Admin => RoleFlags.Admin | RoleFlags.Moderator | RoleFlags.User,
            RoleFlags.Moderator => RoleFlags.Moderator | RoleFlags.User,
            RoleFlags.User => RoleFlags.User,
            _ => throw new ArgumentOutOfRangeException(nameof(baseRole), baseRole, null)
        };
    }

    public static IEnumerable<RoleFlags> GetIndividualRoles(this RoleFlags roleFlags)
    {
        foreach (RoleFlags value in Enum.GetValues(typeof(RoleFlags)))
        {
            if (value == RoleFlags.None) continue;
            if (roleFlags.HasFlag(value)) yield return value;
        }
    }
}