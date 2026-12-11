using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AuthorRepository(ApplicationDbContext applicationDbContext): IAuthorRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    
    public async Task AddAuthorAsync(Author author)
    {
        using var connection = _context.Connection();
        connection.Open();
        var sqlQuery = "insert into authors(name, country) values(@name, @country)";
        await connection.ExecuteAsync(sqlQuery, author);
    }

    public async Task DeleteAuthorAsync(int id)
    {
        using var connection = _context.Connection();
        connection.Open();
        var sqlQuery = "delete from authors where id=@id";
        await connection.ExecuteAsync(sqlQuery, new {id});
    }

    public async Task<Author> GetAuthorAsync(int id)
    {
        using var connection = _context.Connection();
        connection.Open();
        var sqlQuery = "select * from authors where id=@id";
        var author = await connection.QueryFirstOrDefaultAsync<Author>(sqlQuery, new {id});
        if(author != null) return author;
        else return new();
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        using var connection = _context.Connection();
        connection.Open();
        var sqlQuery = "select * from authors";
        var authors = await connection.QueryAsync<Author>(sqlQuery);
        return authors.ToList();
    }

}
