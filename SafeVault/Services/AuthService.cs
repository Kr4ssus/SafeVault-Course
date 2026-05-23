using SafeVault.Database;

namespace SafeVault.Services
{
    public class AuthService
    {
        private readonly UserRepository _users;

        public AuthService(UserRepository users)
        {
            _users = users;
        }

        public AuthResult Register(string username, string password, string role = "User")
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return AuthResult.Fail("Invalid input");
            }

            if (_users.UserExists(username))
            {
                return AuthResult.Fail("User already exists");
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(password);

            _users.CreateUser(username, hash, role);

            return AuthResult.Success();
        }

        public AuthResult Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return AuthResult.Fail("Invalid input");
            }

            string? storedHash = _users.GetPasswordHash(username);

            if (storedHash == null)
            {
                return AuthResult.Fail("User not found");
            }

            bool valid = BCrypt.Net.BCrypt.Verify(password, storedHash);

            if (!valid)
            {
                return AuthResult.Fail("Invalid credentials");
            }

            string role = _users.GetUserRole(username) ?? "User";

            return AuthResult.Success(role);
        }

        public class AuthResult
        {
            public bool Succeeded { get; }
            public string? Role { get; }
            public string? Error { get; }

            private AuthResult(bool succeeded, string? role, string? error)
            {
                Succeeded = succeeded;
                Role = role;
                Error = error;
            }

            public static AuthResult Success(string role = "User")
                => new AuthResult(true, role, null);

            public static AuthResult Fail(string error)
                => new AuthResult(false, null, error);
        }
    }
}