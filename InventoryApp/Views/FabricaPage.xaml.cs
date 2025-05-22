using InventoryApp.ViewModels;

namespace InventoryApp.Views;

public partial class FabricaPage : ContentPage
{
	public FabricaPage()
	{
		InitializeComponent();
	}

    private void OnPorcentajeChanged(object sender, TextChangedEventArgs e)
    {
        if (BindingContext is FabricaViewModel vm)
        {
            if (int.TryParse(e.NewTextValue, out int nuevoValor))
            {
                vm.PorcentajeUtilidad = nuevoValor;
            }
        }
    }

    private async void OnVolverInicioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///IndexPage");
    }
}