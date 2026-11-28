using System;

namespace Pr4.Common.DTOs
{

    public struct User
    {
        public int Id;
        public string Login;
        public string Role;
        public DateTime CreatedAt;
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