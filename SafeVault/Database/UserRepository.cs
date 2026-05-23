using Microsoft.Data.Sqlite;

namespace SafeVault.Database
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("Sqlite")
                ?? throw new InvalidOperationException("Missing connection string");
        }

        public bool UserExists(string username)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
            """
            SELECT 1
            FROM Users
            WHERE Username = $username
            LIMIT 1;
            """;

            command.Parameters.AddWithValue("$username", username);

            return command.ExecuteScalar() != null;
        }

        public void CreateUser(string username, string passwordHash, string role)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
            """
            INSERT INTO Users (Username, PasswordHash, Role)
            VALUES ($username, $passwordHash, $role);
            """;

            command.Parameters.AddWithValue("$username", username);
            command.Parameters.AddWithValue("$passwordHash", passwordHash);
            command.Parameters.AddWithValue("$role", role);

            command.ExecuteNonQuery();
        }

        public string? GetPasswordHash(string username)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
            """
            SELECT PasswordHash
            FROM Users
            WHERE Username = $username;
            """;

            command.Parameters.AddWithValue("$username", username);

            return command.ExecuteScalar() as string;
        }

        public string? GetUserRole(string username)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
            """
            SELECT Role
            FROM Users
            WHERE Username = $username;
            """;

            command.Parameters.AddWithValue("$username", username);

            return command.ExecuteScalar() as string;
        }
    }
}