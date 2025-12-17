using BookList.App.Services;
using BookList.App.Models;

namespace BookList.App.Pages;

public partial class AddBookPage : ContentPage
{
    private readonly IBookService _service;

    public AddBookPage(IBookService service)
    {
        try
        {
            InitializeComponent();
            _service = service;
            StatusPicker.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Failed to initialize page: {ex.Message}", "OK").Wait();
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
    } //==> deze knop werkt voor een of andere reden niet ... terwijl ik helemaal dezelfde logica gebruik als de cancel knop van de editbook.

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text) || string.IsNullOrWhiteSpace(AuthorEntry.Text))
            {
                await DisplayAlert("Validation", "Title and Author are required", "OK");
                return;
            }

            var status = StatusPicker.SelectedIndex switch
            {
                1 => BookStatus.Reading,
                2 => BookStatus.Finished,
                _ => BookStatus.ToRead
            };

            int? rating = RatingPicker.SelectedIndex >= 0
                ? int.Parse(RatingPicker.SelectedItem.ToString()!)
                : null;

            var book = new Book
            {
                Title = TitleEntry.Text,
                Author = AuthorEntry.Text,
                Status = status,
                Rating = rating,
                Notes = NotesEditor.Text
            };

            await _service.AddAsync(book);

            TitleEntry.Text = string.Empty;
            AuthorEntry.Text = string.Empty;
            StatusPicker.SelectedIndex = 0;
            RatingPicker.SelectedIndex = -1;
            NotesEditor.Text = string.Empty;

            await Shell.Current.GoToAsync("//BooksPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed: {ex.Message}", "OK");
        }
    }
}
