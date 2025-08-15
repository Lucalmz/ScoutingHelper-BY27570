using System.Threading.Tasks;
using System.Linq;
using ScoutingHelper.Data;
using ScoutingHelper.Helpers;
using ScoutingHelper.Models;

namespace ScoutingHelper.Services
{
    public class AuthService
    {
        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            using var db = new ScoutingContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return null;
            if (PasswordHasher.Verify(password, user.PasswordHash)) return user;
            return null;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            using var db = new ScoutingContext();
            if (db.Users.Any(u => u.Username == username)) return false;
            var user = new User { Username = username, PasswordHash = PasswordHasher.Hash(password), DisplayName = username };
            db.Users.Add(user);
            db.SaveChanges();
            return true;
        }
    }
}