using System;
using Microsoft.Data.Sqlite;

public sealed class SQLiteHandler
{
    private static readonly Lazy<SQLiteHandler> _instance =
        new Lazy<SQLiteHandler>(() => new SQLiteHandler());

    private readonly string _connectionString;

    private SqliteConnection _connection;

    private SQLiteHandler()
    {
        _connectionString = "Data Source=database.db";
    }

    public static SQLiteHandler Instance => _instance.Value;

    public SqliteConnection CreateConnection()
    {
        if (_connection != null) return _connection;

        _connection = new SqliteConnection(_connectionString);
        _connection.Open();

        return _connection;
    }

    public void CloseConnection()
    {
        _connection.Close();
    }
}