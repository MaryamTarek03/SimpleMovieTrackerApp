using FriendsMovieLists.Models;
using Microsoft.AspNetCore.Identity;

namespace FriendsMovieLists.Services;

public class PasswordHasher : IPasswordHasher<User>
{
    private readonly PasswordHasher<User> _hasher = new();
    // public string Hash(string password)
    // {
    //     return _hasher.HashPassword(null!, password);
    // }
    //
    // public bool Verify(string password, string hash)
    // {
    //     var result = _hasher.VerifyHashedPassword(null!, hash, password);
    //     return result == PasswordVerificationResult.Success;
    // }

    public string HashPassword(User user, string password)
    {
        return _hasher.HashPassword(user, password);
    }

    public PasswordVerificationResult VerifyHashedPassword(User user, string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        return PasswordVerificationResult.Success;
    }
}