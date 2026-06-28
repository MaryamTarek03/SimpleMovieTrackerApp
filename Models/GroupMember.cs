namespace FriendsMovieLists.Models;

public class GroupMember
{
    public Guid Id { get; set; }
    public bool IsOwner { get; set; }
    
    public Guid GroupId { get; set; }
    public Group Group { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; }
    
    public DateTime JoinedAt { get; set; }
}