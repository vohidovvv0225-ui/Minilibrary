
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AuthorRepository
{
    private Database database = new Database();
    
    public async Task Add(Author author)
    {
        using var con = database.Connection();

        string s = "INSERT INTO authors (name, country) VALUES (@Name, @Country)";

        await con.ExecuteAsync(s, author);
    }

    public async Task Delete(int id)
    {
        using var con = database.Connection();

        string s = "DELETE FROM authors WHERE id = @id";

        await con.ExecuteAsync(s, new { id });
    }

    public async Task<List<Author>> GetAll()
    {
        using var conn = database.Connection();

        string s = "SELECT * FROM authors";

        var authors = await conn.QueryAsync<Author>(s);

        return authors.ToList();
    }

    public async Task<Author?> GetById(int id)
    {
        using var conn = database.Connection();

        string s = "SELECT * FROM authors WHERE id = @id";

        return await conn.QueryFirstOrDefaultAsync<Author>(s, new { id });
    }

    public async Task Update(Author author)
    {
        using var con = database.Connection();

        string s = "UPDATE authors SET name = @Name, country = @Country WHERE id = @Id";

        await con.ExecuteAsync(s, author);
    }
}
