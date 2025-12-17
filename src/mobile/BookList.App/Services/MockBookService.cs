using BookList.App.Models;

namespace BookList.App.Services;

public class MockBookService : IBookService
{
    private readonly List<Book> _books = new()
    {
        new Book{ Id=1, Title="Clean Code", Author="Robert C. Martin", Status=BookStatus.ToRead },
        new Book{ Id=2, Title="The Pragmatic Programmer", Author="Andrew Hunt", Status=BookStatus.Reading },
        new Book{ Id=3, Title="Design Patterns", Author="GoF", Status=BookStatus.Finished, Rating=5 }
    };

    public Task<IReadOnlyList<Book>> GetAllAsync(BookStatus? status = null, string? query = null)
    {
        IEnumerable<Book> q = _books;
        if (status.HasValue) q = q.Where(b => b.Status == status);
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                           || b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult((IReadOnlyList<Book>)q.OrderBy(b => b.Title).ToList());
    }

    public Task<Book?> GetAsync(int id) => Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

    public Task<Book> AddAsync(Book book)
    {
        book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        _books.Add(book);
        return Task.FromResult(book);
    }

    public Task<Book> UpdateAsync(Book book)
    {
        var idx = _books.FindIndex(b => b.Id == book.Id);
        if (idx >= 0) _books[idx] = book;
        return Task.FromResult(book);
    }

    public Task DeleteAsync(int id)
    {
        _books.RemoveAll(b => b.Id == id);
        return Task.CompletedTask;
    }
}