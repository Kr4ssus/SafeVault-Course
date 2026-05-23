using Microsoft.Data.Sqlite;
using System.Data;

namespace SafeVault.Tests;

public static class TestDatabase
{
    public static IDbConnection Create()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText =
        @"
        CREATE TABLE Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL
        );
        ";
        cmd.ExecuteNonQuery();

        return connection;
    }
}