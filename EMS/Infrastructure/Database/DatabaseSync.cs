using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.Database;

public sealed class DatabaseSync
{
    private static readonly Lazy<DatabaseSync> InstanceHolder =
        new Lazy<DatabaseSync>(() => new DatabaseSync());

    private SqlConnection? _connection;
    private SqlTransaction? _transaction;

    private DatabaseSync()
    {
    }

    public static DatabaseSync Instance
    {
        get { return InstanceHolder.Value; }
    }

    public async Task<SqlConnection> OpenConnectionAsync()
    {
        if (_connection == null)
        {
            _connection = DatabaseConnection.GetConnection();
        }

        if (_connection.State != ConnectionState.Open)
        {
            await _connection.OpenAsync();
        }

        return _connection;
    }

    public async Task CloseConnectionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        if (_connection != null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
            _connection = null;
        }
    }

    public async Task BeginTransactionAsync()
    {
        SqlConnection connection = await OpenConnectionAsync();
        _transaction = (SqlTransaction)await connection.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> ExecuteNonQueryAsync(string procedureName, params SqlParameter[] parameters)
    {
        SqlConnection connection = await OpenConnectionAsync();
        using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
        {
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<object?> ExecuteScalarAsync(string procedureName, params SqlParameter[] parameters)
    {
        SqlConnection connection = await OpenConnectionAsync();
        using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
        {
            return await command.ExecuteScalarAsync();
        }
    }

    public async Task<List<T>> ExecuteReaderAsync<T>(
        string procedureName,
        Func<SqlDataReader, T> mapper,
        params SqlParameter[] parameters)
    {
        List<T> rows = new List<T>();
        SqlConnection connection = await OpenConnectionAsync();
        using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
        {
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    rows.Add(mapper(reader));
                }
            }
        }
        return rows;
    }

    private SqlCommand CreateCommand(SqlConnection connection, string procedureName, SqlParameter[] parameters)
    {
        SqlCommand command = new SqlCommand(procedureName, connection);
        command.CommandType = CommandType.StoredProcedure;

        if (_transaction != null)
        {
            command.Transaction = _transaction;
        }

        command.Parameters.AddRange(parameters);
        return command;
    }
}
