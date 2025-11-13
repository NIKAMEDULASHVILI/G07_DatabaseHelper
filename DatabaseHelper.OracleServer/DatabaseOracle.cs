using System.Data;
using Oracle.ManagedDataAccess.Client;
using DatabaseHelper.Shared.Abstract;

namespace DatabaseHelper.OracleServer;

public sealed class DatabaseOracle : DatabaseAbstract
{
    public DatabaseOracle(string connectionString) : base(connectionString) { }
    protected override IDbConnection CreateConnection(string connectionString)
    {
        return new OracleConnection(connectionString);
    }
    protected override IDbCommand CreateCommand()
    {
        return new OracleCommand();
    }
}
