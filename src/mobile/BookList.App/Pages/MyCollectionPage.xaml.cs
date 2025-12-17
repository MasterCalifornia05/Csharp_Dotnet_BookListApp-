using BookList.App.ViewModels;
using BookList.App.Services;
using BookList.App.Models;

namespace BookList.App.Pages;

public partial class MyCollectionPage : ContentPage
{
    private readonly BooksViewModel _vm;
    private readonly IBookService _service;
    private Button? _lastFilterButton;

    public MyCollectionPage(BooksViewModel viewModel, IBookService service)
    {
        InitializeComponent();
        _vm = viewModel;
        _service = service;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _vm.LoadCommand.Execute(null);
        }
        catch { }
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is not Button btn) return;
            var param = btn.CommandParameter as string;

            if (_lastFilterButton != null)
                _lastFilterButton.BackgroundColor = Color.FromArgb("#D0D0D0");

            btn.BackgroundColor = Color.FromArgb("#005BBB");
            _lastFilterButton = btn;

            if (param == "All")
            {
                _vm.FilterStatus = null;
            }
            else if (int.TryParse(param, out var status))
            {
                _vm.FilterStatus = (BookStatus)status;
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnBookSelected(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection.FirstOrDefault() is Book book)
            {
                await Shell.Current.GoToAsync($"//bookdetail?id={book.Id}");
            }
            if (sender is CollectionView cv) cv.SelectedItem = null;
        }
        catch { }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button btn && btn.BindingContext is Book book)
            {
                await Shell.Current.GoToAsync($"//bookdetail?id={book.Id}");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button btn && btn.BindingContext is Book book)
            {
                bool confirm = await DisplayAlert("Delete", "Are you sure?", "Yes", "No");
                if (confirm)
                {
                    await _service.DeleteAsync(book.Id);
                    _vm.LoadCommand.Execute(null);
                }
            }
        }
        catch { }
    }
}
