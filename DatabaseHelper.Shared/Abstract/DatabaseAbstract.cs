using DatabaseHelper.Shared.Interfaces;
using System.Data;

namespace DatabaseHelper.Shared.Abstract;

public abstract class DatabaseAbstract : IDatabase
{
    private readonly string _connectionString;
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;

    protected DatabaseAbstract(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public string ConnectionString => _connectionString;

    protected abstract IDbConnection CreateConnection(string connectionString);
    protected abstract IDbCommand CreateCommand();

    public IDbConnection GetConnection() => _connection ??= CreateConnection(_connectionString);

    public IDbCommand GetCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = CreateCommand();
        command.Connection = GetConnection();
        command.CommandText = commandText;
        command.CommandType = commandType;
        command.Transaction = _transaction;

        foreach (var p in parameters)
            command.Parameters.Add(p);

        return command;
    }

    public IDbCommand GetCommand(string commandText, params IDbDataParameter[] parameters)
    {
        return GetCommand(commandText, CommandType.Text, parameters);
    }

    public int ExecuteNonQuery(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteNonQuery();
    }

    public int ExecuteNonQuery(string commandText, params IDbDataParameter[] parameters)
    {
        return ExecuteNonQuery(commandText, CommandType.Text, parameters);
    }

    public object? ExecuteScalar(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteScalar();
    }
    public object? ExecuteScalar(string commandText, params IDbDataParameter[] parameters)
    {
        return ExecuteScalar(commandText, CommandType.Text, parameters);
    }

    public IDataReader ExecuteReader(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteReader();
    }

    public IDataReader ExecuteReader(string commandText, params IDbDataParameter[] parameters)
    {
        return ExecuteReader(commandText, CommandType.Text, parameters);
    }

    public void OpenConnection()
    {
        var connection = GetConnection();
        if (connection.State != ConnectionState.Open)
            connection.Open();
    }

    public void CloseConnection()
    {
        var connection = GetConnection();
        if (connection.State != ConnectionState.Closed)
            connection.Close();
    }

    public IDbTransaction BeginTransaction()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }
        OpenConnection();
        _transaction = _connection.BeginTransaction();
        return _transaction;
    }

    public void CommitTransaction()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction in progress.");
        }
        _transaction.Commit();
        _transaction.Dispose();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction in progress.");
        }
        _transaction.Rollback();
        _transaction.Dispose();
        _transaction = null;
    }
    private IDbCommand CreateOpenCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters)
    {
        var command = GetCommand(commandText, commandType, parameters);
        if (command.Connection.State != ConnectionState.Open)
            command.Connection.Open();
        return command;
    }

    public void Dispose()
    {
        if (_transaction != null)
        {
            RollbackTransaction();
        }
        if (_connection != null)
        {
            CloseConnection();
            _connection.Dispose();
            _connection = null;
        }
    }
}
