namespace InventoryApp.Views;

public partial class IndexPage : ContentPage
{
    public IndexPage()
    {
        InitializeComponent();
    }

    private async void OnInventarioTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///EstanteriaPage");
    }

    private async void OnInsumoTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///InsumoPage");
    }

    private async void OnProductoBaseTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///ProductoBasePage");
    }

    private async void OnFabricaTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///FabricaPage");
    }

    private async void OnRecetaTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///RecetaPage");
    }
}