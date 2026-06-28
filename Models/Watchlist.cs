namespace FriendsMovieLists.Models;

public class Watchlist
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    
    public Guid GroupId { get; set; }
    public Group Group { get; set; }
    
    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; }
    
    public List<WatchlistMovie> Movies { get; set; }
}