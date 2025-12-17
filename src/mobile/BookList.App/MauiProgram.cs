using Microsoft.Extensions.Logging;
using BookList.App.Services;
using BookList.App.Pages;
using BookList.App.ViewModels;

namespace BookList.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.Services.AddSingleton<HttpClient>();
		builder.Services.AddSingleton<IBookService, HttpBookService>();

		builder.Services.AddSingleton<BooksViewModel>();
		builder.Services.AddTransient<BookDetailViewModel>();

		builder.Services.AddTransient<BooksPage>();
		builder.Services.AddTransient<BookDetailPage>();
		builder.Services.AddTransient<AddBookPage>();
		builder.Services.AddTransient<MyCollectionPage>();

		return builder.Build();
	}
}
