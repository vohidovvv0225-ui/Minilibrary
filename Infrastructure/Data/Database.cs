using Npgsql;
namespace Infrastructure.Data;

 public class Database
{
    private string connectionstring="Host=localhost; Port=5434; Database=booklibrary; Username=postgres; Password=0000";

    public NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(connectionstring);
    }
}