namespace FriendsMovieLists.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }
    // public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string? AvatarUrl { get; set; }
    
    public List<Group> Groups { get; set; }
    public List<Watchlist> Watchlists { get; set; }
    
    DateTime CreatedAt { get; set; }
}