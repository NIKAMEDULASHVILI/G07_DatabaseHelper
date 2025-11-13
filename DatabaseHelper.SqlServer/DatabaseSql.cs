using System.Data;
using Microsoft.Data.SqlClient;
using DatabaseHelper.Shared.Abstract;

namespace DatabaseHelper.SqlServer;

public sealed class DatabaseSql : DatabaseAbstract
{
    public DatabaseSql(string connectionString) : base(connectionString) { }

    protected override IDbConnection CreateConnection(string connectionString)
    {
        return new SqlConnection(connectionString);
    }

    protected override IDbCommand CreateCommand()
    {
        return new SqlCommand();
    }
}