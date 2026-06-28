namespace FriendsMovieLists.Models;

public class Review
{
    public Guid Id { get; set; }
    public decimal Rating { get; set; }
    public string Comment { get; set; }
    
    public Guid MovieId { get; set; }
    public WatchlistMovie Movie { get; set; }

    public Guid AuthorId { get; set; }
    public User Author { get; set; }

    public DateTime CreatedAt { get; set; }
}