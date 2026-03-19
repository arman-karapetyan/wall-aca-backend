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

    public static string GetPrimaryRoleName(this RoleFlags flags)
    {
        if (flags.HasFlag(RoleFlags.Admin)) return nameof(RoleFlags.Admin);
        if (flags.HasFlag(RoleFlags.Moderator)) return nameof(RoleFlags.Moderator);
        if (flags.HasFlag(RoleFlags.User)) return nameof(RoleFlags.User);
        return nameof(RoleFlags.None);
    }
    
    public static RoleFlags GetRoleFlags(this int roleFlags)
    {
        return (RoleFlags)roleFlags;
    }
    
    public static int ToRoleFlagsInt(this RoleFlags roleFlags)
    {
        return (int)roleFlags;
    }
}