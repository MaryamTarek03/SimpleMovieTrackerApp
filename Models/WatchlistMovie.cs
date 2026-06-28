using FriendsMovieLists.Models.Enums;

namespace FriendsMovieLists.Models;

public class WatchlistMovie
{
    public Guid Id { get; set; }
    public int TmdbId { get; set; }
    public bool IsWatched { get; set; }
    
    public Guid WatchlistId { get; set; }
    public Watchlist Watchlist { get; set; }
    
    public Guid AddedById { get; set; }
    public User AddedBy { get; set; }
    
    public CleanStatus CleanStatus { get; set; } =  CleanStatus.Unknown;
    public DateTime AddedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}