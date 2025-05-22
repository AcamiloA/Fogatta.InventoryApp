namespace InventoryApp.Views;

public partial class InsumoPage : ContentPage
{
	public InsumoPage()
	{
		InitializeComponent();
	}
    private async void OnVolverInicioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///IndexPage");
    }
}