using RestApi.Entities.Enums;

namespace RestApi.Entities;

public static class Roles
{
    public const string User = nameof(UserRole.User);
    public const string Admin = nameof(UserRole.Admin);

    public static string ToString(UserRole role) => role.ToString();

    public static UserRole FromString(string role) => Enum.Parse<UserRole>(role);
}
