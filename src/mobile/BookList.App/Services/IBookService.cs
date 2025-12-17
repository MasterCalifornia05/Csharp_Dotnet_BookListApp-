using BookList.App.Models;

namespace BookList.App.Services;

public interface IBookService
{
    Task<IReadOnlyList<Book>> GetAllAsync(BookStatus? status = null, string? query = null);
    Task<Book?> GetAsync(int id);
    Task<Book> AddAsync(Book book);
    Task<Book> UpdateAsync(Book book);
    Task DeleteAsync(int id);
}