using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(IAuthorRepository authorRepository) : ControllerBase
{
    private readonly IAuthorRepository repository = authorRepository;

    [HttpGet]
    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await repository.GetAuthorsAsync();
    }

    [HttpPost]
    public async Task<IActionResult> AddAuthor(Author author)
    {
        await repository.AddAuthorAsync(author);
        return Ok();
    }
}
