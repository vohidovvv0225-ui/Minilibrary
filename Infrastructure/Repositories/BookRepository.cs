
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class BookRepository
{
    private Database database = new Database();

    public async Task Add(Book book)
    {

        using var conn = database.Connection();

        string s = "INSERT INTO books (title, authorid, published) VALUES (@Title, @AuthorId, @Published)";

        await conn.ExecuteAsync(s, book);
    }

    public async Task Delete(int id)
    {
        using var conn = database.Connection();

        string s = "DELETE FROM books WHERE id = @id";

        await conn.ExecuteAsync(s, new { id });
    }

    public async Task<List<Book>> GetAll()
    {
        using var conn = database.Connection();

        string s = "SELECT * FROM books";

        var books = await conn.QueryAsync<Book>(s);

        return books.ToList();
    }

    public async Task<Book?> GetById(int id)
    {
        using var conn = database.Connection();

        string s = "SELECT * FROM books WHERE id = @id";

        return await conn.QueryFirstOrDefaultAsync<Book>(s, new { id });
    }

    public async Task Update(Book book)
    {
        using var conn = database.Connection();

        string s = "UPDATE books SET title = @Title, authorid = @AuthorId, published = @Published WHERE id = @Id";

        await conn.ExecuteAsync(s, book);
    }
}
