using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using InventoryApp.Models;
using InventoryApp.Services;

namespace InventoryApp.ViewModels;

public class InsumoViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Insumo> Insumos { get; set; } = [];

    public List<string> UnidadesDisponibles { get; } = ["g", "kg", "ml", "l", "unidad"];

    private string nuevaUnidad;
    public string NuevaUnidad
    {
        get => nuevaUnidad;
        set { nuevaUnidad = value; OnPropertyChanged(nameof(NuevaUnidad)); }
    }

    public string NuevoNombre { get; set; }
    public decimal NuevoPrecio { get; set; }

    private double nuevaCantidad;
    public double NuevaCantidad
    {
        get => nuevaCantidad;
        set { nuevaCantidad = value; OnPropertyChanged(nameof(NuevaCantidad)); }
    }

    public ICommand AgregarInsumoCommand { get; }
    public ICommand EliminarInsumoCommand { get; }
    public ICommand EditarInsumoCommand { get; }

    public InsumoViewModel()
    {
        AgregarInsumoCommand = new Command(async () => await AgregarInsumo());
        EliminarInsumoCommand = new Command<Insumo>(async (insumo) => await EliminarInsumo(insumo));
        EditarInsumoCommand = new Command<Insumo>(async (insumo) => await EditarInsumo(insumo));
        _ = CargarInsumos();
    }

    public async Task CargarInsumos()
    {
        await InsumoService.Init();
        var lista = await InsumoService.GetInsumosAsync();
        Insumos.Clear();
        foreach (var i in lista)
            Insumos.Add(i);
    }

    public async Task AgregarInsumo()
    {
        if (string.IsNullOrWhiteSpace(NuevoNombre) || NuevoPrecio <= 0)
            return;

        Insumo nuevo = new() 
        {
            Nombre = NuevoNombre,
            Unidad = NuevaUnidad,
            PrecioTotal = NuevoPrecio,
            CantidadTotal = NuevaCantidad
        };

        await InsumoService.AddInsumoAsync(nuevo);
        Insumos.Add(nuevo);

        // Limpiar campos
        NuevoNombre = string.Empty;
        NuevaUnidad = string.Empty;
        NuevoPrecio = 0;
        NuevaCantidad = 0;
        OnPropertyChanged(nameof(NuevaCantidad));
        OnPropertyChanged(nameof(NuevoNombre));
        OnPropertyChanged(nameof(NuevaUnidad));
        OnPropertyChanged(nameof(NuevoPrecio));
    }

    private async Task EliminarInsumo(Insumo insumo)
    {
        if (await Application.Current.MainPage.DisplayAlert("Eliminar", $"¿Eliminar insumo '{insumo.Nombre}'?", "Sí", "No"))
        {
            await InsumoService.DeleteInsumoAsync(insumo);
            Insumos.Remove(insumo);
        }
    }

    private async Task EditarInsumo(Insumo insumo)
    {
        string nuevoNombre = await Application.Current.MainPage.DisplayPromptAsync("Editar", "Nombre:", initialValue: insumo.Nombre);
        string nuevaUnidad = await Application.Current.MainPage.DisplayPromptAsync("Editar", "Unidad:", initialValue: insumo.Unidad);
        string nuevoPrecioStr = await Application.Current.MainPage.DisplayPromptAsync("Editar", "Precio unitario:", initialValue: insumo.PrecioTotal.ToString());

        if (decimal.TryParse(nuevoPrecioStr, out decimal nuevoPrecio))
        {
            insumo.Nombre = nuevoNombre;
            insumo.Unidad = nuevaUnidad;
            insumo.PrecioTotal = nuevoPrecio;

            await InsumoService.AddInsumoAsync(insumo); 
            await CargarInsumos(); 
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string nombre) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
}
