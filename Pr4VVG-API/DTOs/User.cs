namespace Pr4VVG_API.DTOs;

public record struct Role(string Name);

public struct User(Models.User user)
{
    public int Id = user.Id;
    public string Login = user.Login;
    public Role Role = new(user.Role.Name);
    public DateTime CreatedAt = user.CreatedAt;
}

public struct UserLoginRegister
{
    public string Login;
    public string Password;
}

public struct UserLoginAnswer
{
    public string Token;
}

public struct FavoriteNew
{
    public int ProductId;
}
