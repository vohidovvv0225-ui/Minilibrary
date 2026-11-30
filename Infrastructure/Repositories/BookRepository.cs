using System.Runtime.Intrinsics.X86;
using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    public void Add(Book book)
    {
        using var conn = Database.Connection();
        conn.Open();
        var s = "insert into Books (title,authorId,published) values (@title,@authorid,@published)";
        conn.Execute(s,book);
    }

    public void Delete(int id)
    {
        using var conn=Database.Connection();
        conn.Open();
        var s="delete from books where Id=@id";
        conn.Execute(s,new {id});
    }

    public List<Book> GetAll()
    {
        using var conn = Database.Connection();
        conn.Open();
        var s = "select * from books";
        return conn.Query<Book>(s).ToList();
    }

    public Book? GetById(int id)
    {
        using var cn = Database.Connection();
        cn.Open();
        var s="select * from books where Id=@id";
        return cn.QueryFirstOrDefault<Book>(s,new {id});
    }

    public void Update(Book book)
    {
        using var con = Database.Connection();
        con.Open();
        var s= "update Books SET title = @Title,authorId = @AuthorId, published = @Published where id = @Id";
        con.Execute(s,book);
    }

}
