using BookList.Api.Data;
using BookList.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookList.Api.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly BookDbContext _db;
    public BooksController(BookDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll([FromQuery] BookStatus? status, [FromQuery] string? query)
    {
        IQueryable<Book> q = _db.Books.AsQueryable();
        if (status.HasValue) q = q.Where(b => b.Status == status);
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(b => EF.Functions.Like(b.Title, "%" + query + "%") || EF.Functions.Like(b.Author, "%" + query + "%"));
        return Ok(await q.OrderBy(b => b.Title).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> Get(int id)
    {
        var b = await _db.Books.FindAsync(id);
        return b is null ? NotFound() : Ok(b);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return Created($"/books/{book.Id}", book);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Book>> Update(int id, [FromBody] Book book)
    {
        if (id != book.Id) return BadRequest("Id mismatch");
        var exists = await _db.Books.AnyAsync(b => b.Id == id);
        if (!exists) return NotFound();
        _db.Entry(book).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return Ok(book);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await _db.Books.FindAsync(id);
        if (b is null) return NotFound();
        _db.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}