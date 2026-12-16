using System;

namespace Pr4.Common.DTOs
{

    public struct Review
    {
        public int Id { get; set; }
        public User User { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public struct ReviewNew
    {
        public int Product;
        public int Rating;
        public string? Comment;
    }
}