using InventoryApp.ViewModels;

namespace InventoryApp.Views;

public partial class EstanteriaPage : ContentPage
{
	public EstanteriaPage()
	{
		InitializeComponent();
	}

    private async void OnVolverInicioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///IndexPage");
    }

    private void OnAgregarAsignacionClicked(object sender, EventArgs e)
    {
        if (BindingContext is EstanteriaViewModel vm)
        {
            vm.MostrarFormularioAsignacion = true;
            vm.NombreEstanteria = string.Empty;
            vm.CantidadAsignada = 0;
            vm.OnPropertyChanged(nameof(vm.NombreEstanteria));
            vm.OnPropertyChanged(nameof(vm.CantidadAsignada));
        }
    }

    private void OnCancelarFormulario(object sender, EventArgs e)
    {
        if (BindingContext is EstanteriaViewModel vm)
        {
            vm.MostrarFormularioAsignacion = false;
            vm.NombreEstanteria = string.Empty;
            vm.CantidadAsignada = 0;
            vm.OnPropertyChanged(nameof(vm.NombreEstanteria));
            vm.OnPropertyChanged(nameof(vm.CantidadAsignada));
        }
    }
}