using System.Data;

namespace DatabaseHelper.Shared.Interfaces;

public interface IDatabase : IDisposable
{
    string ConnectionString { get; }
    IDbConnection GetConnection();
    IDbCommand GetCommand(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    IDbCommand GetCommand(string commandText, params IDbDataParameter[] parameters);
    int ExecuteNonQuery (string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    int ExecuteNonQuery(string commandText, params IDbDataParameter[] parameters);
    object? ExecuteScalar(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    object? ExecuteScalar(string commandText, params IDbDataParameter[] parameters);
    IDataReader ExecuteReader(string commandText, CommandType commandType, params IDbDataParameter[] parameters);
    IDataReader ExecuteReader(string commandText, params IDbDataParameter[] parameters);
    IDbTransaction BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
    void OpenConnection();
    void CloseConnection();
}
