namespace Vistro.Domain.Enums;

public static class UserRole
{
    public const string Admin = "Admin";
    public const string Student = "Student";
    public const string ShopOwner = "ShopOwner";

    public static readonly string[] All = [Admin, Student, ShopOwner];
}
