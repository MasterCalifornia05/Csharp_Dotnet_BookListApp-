using System.Windows.Input;
using BookList.App.Models;
using BookList.App.Services;

namespace BookList.App.ViewModels;

public class BookDetailViewModel : BaseViewModel
{
    private readonly IBookService _service;
    private Book _book = new();
    public Book Book { get => _book; set { _book = value; OnPropertyChanged(); } }

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public BookDetailViewModel(IBookService service)
    {
        _service = service;
        SaveCommand = new Command(async () => await SaveAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());
    }

    public async Task LoadAsync(int id)
        => Book = await _service.GetAsync(id) ?? new Book();

    private async Task SaveAsync()
    {
        if (Book.Id == 0) await _service.AddAsync(Book);
        else await _service.UpdateAsync(Book);
        await Shell.Current.GoToAsync("//MyCollectionPage");
    }

    private async Task DeleteAsync()
    {
        if (Book.Id != 0) await _service.DeleteAsync(Book.Id);
        await Shell.Current.GoToAsync("//MyCollectionPage");
    }
}