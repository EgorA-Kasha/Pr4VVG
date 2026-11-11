namespace Pr4VVG_API.DTOs;

public record struct Role(string Name);

public struct User
{
    public int Id;
    public string Login;
    public Role Role;
    public DateTime CreatedAt;
}

public struct UserLoginRegister
{
    public string Login;
    public string Password;
}

public struct FavoriteNew
{
    public int ProductId;
}
