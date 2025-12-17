using System.Collections.ObjectModel;
using System.Windows.Input;
using BookList.App.Models;
using BookList.App.Services;

namespace BookList.App.ViewModels;

public class BooksViewModel : BaseViewModel
{
    private readonly IBookService _service;
    public ObservableCollection<Book> Books { get; } = new();

    private BookStatus? _filterStatus;
    public BookStatus? FilterStatus
    {
        get => _filterStatus;
        set { _filterStatus = value; OnPropertyChanged(); LoadCommand.Execute(null); }
    }

    private string? _query;
    public string? Query
    {
        get => _query;
        set { _query = value; OnPropertyChanged(); LoadCommand.Execute(null); }
    }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }

    public BooksViewModel(IBookService service)
    {
        _service = service;
        LoadCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await AddAsync());
        DeleteCommand = new Command<Book>(async b => await DeleteAsync(b));
    }

    private async Task LoadAsync()
    {
        if (IsBusy) return; IsBusy = true;
        try
        {
            Books.Clear();
            var items = await _service.GetAllAsync(FilterStatus, Query);
            foreach (var b in items) Books.Add(b);
        }
        finally { IsBusy = false; }
    }

    private async Task AddAsync()
    {
        await Shell.Current.GoToAsync("addbook");
    }

    private async Task DeleteAsync(Book? b)
    {
        if (b is null) return;
        await _service.DeleteAsync(b.Id);
        await LoadAsync();
    }
}