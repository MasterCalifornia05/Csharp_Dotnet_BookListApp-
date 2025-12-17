using BookList.App.Services;
using BookList.App.ViewModels;
using Microsoft.Maui.Controls;

namespace BookList.App.Pages;

[QueryProperty(nameof(BookId), "id")]
public partial class BookDetailPage : ContentPage
{
    public BookDetailViewModel VM { get; }

    public BookDetailPage(BookDetailViewModel viewModel)
    {
        try
        {
            InitializeComponent();
            VM = viewModel;
            BindingContext = VM;
        }
        catch { }
    }

    private int _bookId;
    public int BookId
    {
        get => _bookId;
        set
        {
            _bookId = value;
            try
            {
                if (value > 0)
                    _ = VM.LoadAsync(value);
                else
                    VM.Book = new BookList.App.Models.Book();
            }
            catch { }
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("//mycollection");
        }
        catch (Exception ex)
        {

            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");

        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            if (VM.Book.Id == 0) return;
            bool confirm = await DisplayAlert("Delete", "Are you sure?", "Yes", "No");
            if (confirm)
            {
                VM.DeleteCommand.Execute(null);
                await Shell.Current.GoToAsync("//MyCollectionPage");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}