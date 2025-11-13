using System.Data;
using MySql.Data.MySqlClient;
using DatabaseHelper.Shared.Abstract;

namespace DatabaseHelper.MySqlServer;

public sealed class DatabaseMySql : DatabaseAbstract
{
    public DatabaseMySql(string connectionString) : base(connectionString) { }
    protected override IDbConnection CreateConnection(string connectionString)
    {
        return new MySqlConnection(connectionString);
    }
    protected override IDbCommand CreateCommand()
    {
        return new MySqlCommand();
    }
}
