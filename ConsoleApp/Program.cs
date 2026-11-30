Console.WriteLine("Hello, World!");
using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    public void Add(Author author)
    {
        using var con = Database.Connection();
        con.Open();
        var s = "insert into authors (Name,Country) values (@Name,@Country)";
        con.Execute(s,author);
    }

    public void Delete(int id)
    {
        using var con = Database.Connection();
        con.Open();
        var s = "Delete from Authors where Id=@id";
        con.Execute(s,new {id});
    }

    public List<Author> GetAll()
    {
        using var conn = Database.Connection();
        conn.Open();
        var s="select * from Authors";
        return conn.Query<Author>(s).ToList();
    }

    public Author? GetById(int id)
    {
        using var conn = Database.Connection();
        conn.Open();
        var s = "select * from authors where Id=@id";
        return conn.QueryFirstOrDefault<Author>(s, new{id});
    }

    public void Update(Author author)
    {
        using var con = Database.Connection();
        con.Open();
        var s= "UPDATE Authors SET name = @Name, country = @Country WHERE Id = @id";
        con.Execute(s,author);
    }

}
