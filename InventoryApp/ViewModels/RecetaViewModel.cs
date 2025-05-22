using InventoryApp.Models;
using InventoryApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace InventoryApp.ViewModels
{
    public class RecetaViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ProductoBase> Recetas { get; set; } = new();

        public RecetaViewModel()
        {
            _ = CargarRecetas();
        }

        public async Task CargarRecetas()
        {
            List<ProductoBase> productos = await ProductoBaseService.ObtenerTodosConRecetaAsync();
            List<ProductoBase> conReceta = productos
                                            .Where(p => p.InsumosSeleccionados != null && p.InsumosSeleccionados.Any())
                                            .ToList();

            Recetas.Clear();
            foreach (var receta in conReceta)
                Recetas.Add(receta);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
