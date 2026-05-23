using NUnit.Framework;
using SafeVault.Services;
using SafeVault.Database;
using Microsoft.Data.Sqlite;
using System.IO;

namespace SafeVault.Tests;

public class AuthServiceTests
{
    private AuthService _auth = null!;
    private string _dbPath = null!;
    private string _connectionString = null!;

    [SetUp]
    public void Setup()
    {
        // Create isolated temp database per test run
        _dbPath = Path.GetTempFileName();
        _connectionString = $"Data Source={_dbPath}";

        // Initialise schema
        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            CREATE TABLE Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role TEXT NOT NULL
            );
            """;
            cmd.ExecuteNonQuery();
        }

        var repo = new UserRepository(_connectionString);
        _auth = new AuthService(repo);
    }

    [TearDown]
    public void TearDown()
    {
        // Let OS clean up temp files
    }

    [Test]
    public void Register_Should_Create_User()
    {
        var result = _auth.Register("testuser", "password123");

        Assert.That(result.Succeeded, Is.True);
    }

    [Test]
    public void Register_Should_Prevent_Duplicate_User()
    {
        _auth.Register("testuser", "password123");
        var result = _auth.Register("testuser", "password123");

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.Error, Is.EqualTo("User already exists"));
    }

    [Test]
    public void Authenticate_Should_Succeed_With_Valid_Password()
    {
        _auth.Register("testuser", "password123");

        var result = _auth.Authenticate("testuser", "password123");

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Role, Is.EqualTo("User"));
    }

    [Test]
    public void Authenticate_Should_Fail_With_Invalid_Password()
    {
        _auth.Register("testuser", "password123");

        var result = _auth.Authenticate("testuser", "wrong");

        Assert.That(result.Succeeded, Is.False);
    }

    [Test]
    public void Authenticate_Should_Fail_When_User_Does_Not_Exist()
    {
        var result = _auth.Authenticate("nosuchuser", "password123");

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.Error, Is.EqualTo("User not found"));
    }

    [Test]
    public void Password_Should_Be_Hashed_Not_Stored_As_Plaintext()
    {
        _auth.Register("testuser", "password123");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT PasswordHash FROM Users WHERE Username = 'testuser'";

        var hash = cmd.ExecuteScalar()?.ToString();

        Assert.That(hash, Is.Not.Null);
        Assert.That(hash, Does.Not.Contain("password123"));
        Assert.That(hash, Does.Contain("$2")); // bcrypt prefix
    }
}