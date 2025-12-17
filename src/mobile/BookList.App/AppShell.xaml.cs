namespace BookList.App;

using BookList.App.Pages;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("mycollection", typeof(MyCollectionPage));
	}
}
