namespace Pr4VVG_API.DTOs;

public struct User(Models.User user)
{
    public int Id = user.Id;
    public string Login = user.Login;
    public string Role = user.Role.Name;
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
    public int Product;
}
