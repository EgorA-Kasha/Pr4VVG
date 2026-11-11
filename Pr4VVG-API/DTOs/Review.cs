namespace Pr4VVG_API.DTOs;

public struct Review
{
    public int Id;
    public User User;
    public int Rating;
    public string? Comment;
    public DateTime CreatedAt;
}
