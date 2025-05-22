namespace InventoryApp.Views;

public partial class RecetaPage : ContentPage
{
	public RecetaPage()
	{
		InitializeComponent();
	}

    private async void OnVolverInicioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///IndexPage");
    }
}