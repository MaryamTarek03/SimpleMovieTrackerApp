using FriendsMovieLists.Models;
using Microsoft.EntityFrameworkCore;

namespace FriendsMovieLists.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Watchlist> Watchlists { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<WatchlistMovie> Movies { get; set; }
};