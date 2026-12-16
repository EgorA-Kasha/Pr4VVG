using System;

namespace Pr4.Common.DTOs
{

    public struct User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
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
}