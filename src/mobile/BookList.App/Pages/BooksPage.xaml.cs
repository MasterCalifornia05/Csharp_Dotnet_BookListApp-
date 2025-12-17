using BookList.App.Services;
using BookList.App.ViewModels;
using BookList.App.Models;

namespace BookList.App.Pages;

public partial class BooksPage : ContentPage
{
    public BooksViewModel VM { get; }

    public BooksPage(BooksViewModel viewModel)
    {
        InitializeComponent();
        VM = viewModel;
        BindingContext = VM;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            VM.FilterStatus = null;
            VM.Query = null;
            VM.LoadCommand.Execute(null);
        }
        catch { }
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        try
        {
            var b = e.CurrentSelection?.FirstOrDefault() as Book;
            if (b is null) return;
            if (sender is CollectionView cv) cv.SelectedItem = null;
            await Shell.Current.GoToAsync($"bookdetail?id={b.Id}");
        }
        catch { }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("addbook");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}