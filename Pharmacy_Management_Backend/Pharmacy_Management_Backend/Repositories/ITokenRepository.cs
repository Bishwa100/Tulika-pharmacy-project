using Microsoft.AspNetCore.Identity;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(User user);
    }
}
