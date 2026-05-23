using SafeVault.Services;

namespace SafeVault.Database
{
    public class DatabaseSeeder
    {
        private readonly AuthService _auth;

        public DatabaseSeeder(AuthService auth)
        {
            _auth = auth;
        }

        public void SeedDefaults()
        {
            _auth.Register("admin", "admin123", "Admin");
            _auth.Register("user", "user123", "User");
        }
    }
}