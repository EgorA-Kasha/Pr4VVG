using System;

namespace Pr4.Common.DTOs
{

    public struct Review
    {
        public int Id;
        public User User;
        public int Rating;
        public string? Comment;
        public DateTime CreatedAt;
    }

    public struct ReviewNew
    {
        public int Product;
        public int Rating;
        public string? Comment;
    }
}