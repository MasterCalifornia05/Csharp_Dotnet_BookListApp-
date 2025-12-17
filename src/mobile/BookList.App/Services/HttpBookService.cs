using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BookList.App.Models;

namespace BookList.App.Services;

public class HttpBookService : IBookService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public HttpBookService(HttpClient http)
    {
        _http = http;
        _baseUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5000"  // ==> Voor Android emulator host
            : "http://localhost:5000"; // ==> Voor Windows/iOS
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(BookStatus? status = null, string? query = null)
    {
        var url = $"{_baseUrl}/books?";
        if (status.HasValue) url += $"status={status}&";
        if (!string.IsNullOrWhiteSpace(query)) url += $"query={query}&";

        try
        {
            var books = await _http.GetFromJsonAsync<List<Book>>(url);
            return books ?? new List<Book>();
        }
        catch
        {
            return new List<Book>();
        }
    }

    public async Task<Book?> GetAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Book>($"{_baseUrl}/books/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<Book> AddAsync(Book book)
    {
        try
        {
            var response = await _http.PostAsJsonAsync($"{_baseUrl}/books", book);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Book>() ?? book;
        }
        catch
        {
            return book;
        }
    }

    public async Task<Book> UpdateAsync(Book book)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"{_baseUrl}/books/{book.Id}", book);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Book>() ?? book;
        }
        catch
        {
            return book;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await _http.DeleteAsync($"{_baseUrl}/books/{id}");
        }
        catch
        {

        }
    }
}