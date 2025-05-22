using InventoryApp.ViewModels;

namespace InventoryApp.Views;

public partial class ProductoBasePage : ContentPage
{
    public ProductoBaseViewModel ViewModel { get; set; }

    public ProductoBasePage()
    {
        InitializeComponent();
        ViewModel = new ProductoBaseViewModel();
        BindingContext = ViewModel;
    }
    private async void OnVolverInicioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///IndexPage");
    }

    private async void OnRefrescarClicked(object sender, EventArgs e)
    {
        if (BindingContext is ProductoBaseViewModel vm)
        {
            await vm.CargarInsumosDisponibles();
        }
    }
}