using FriendsMovieLists.Data;
using FriendsMovieLists.DTOs;
using FriendsMovieLists.Models;
using FriendsMovieLists.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FriendsMovieLists.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth");
        
        auth.MapPost("/login", async (LoginRequest request, AppDbContext context, IConfiguration config, PasswordHasher hasher) =>
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Username == request.Username);
            if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Results.BadRequest("Invalid credentials");

            var token = JwtService.GenerateToken(user, config);
            
            var response = new LoginResponse(user.Id, user.Name, user.Username, token);
            return Results.Ok(response);
        });

        auth.MapPost("/register", async (RegisterRequest request, AppDbContext context, IConfiguration config, PasswordHasher hasher) =>
        {
            var userExists = await context.Users.FirstOrDefaultAsync(x => x.Username == request.Username) != null;
            if (userExists)
                return Results.BadRequest("Username already exists");
            
            var user = new User()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Username = request.Username,
            };
            
            var passwordHash = hasher.HashPassword(user,  request.Password);
            user.PasswordHash = passwordHash;
            
            context.Users.Add(user);
            await context.SaveChangesAsync();
            
            var token = JwtService.GenerateToken(user, config);
            
            var response = new LoginResponse(user.Id, user.Name, user.Username, token);
            return Results.Ok(response);
        });
    }
}