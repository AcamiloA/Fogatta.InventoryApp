using InventoryApp.Models;
using InventoryApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace InventoryApp.ViewModels
{
    public class ProductoViewModel
    {
        public ObservableCollection<Producto> Productos { get; set; } = new();

        private string nuevoNombre;
        public string NuevoNombre
        {
            get => nuevoNombre;
            set { nuevoNombre = value; OnPropertyChanged(nameof(NuevoNombre)); }
        }

        private string nuevaEstanteria;
        public string NuevaEstanteria
        {
            get => nuevaEstanteria;
            set { nuevaEstanteria = value; OnPropertyChanged(nameof(NuevaEstanteria)); }
        }

        public ICommand AgregarProductoCommand { get; }
        public ICommand EliminarProductoCommand { get; }
        public ICommand EditarProductoCommand { get; }

        public ProductoViewModel()
        {
            AgregarProductoCommand = new Command(async () => await AgregarProducto());
            EliminarProductoCommand = new Command<Producto>(async (p) => await EliminarProducto(p));
            EditarProductoCommand = new Command<Producto>(async (p) => await EditarProducto(p));

            _ = CargarProductos();
        }

        private async Task CargarProductos()
        {
            await DatabaseService.Init();
            var productos = await DatabaseService.GetProductosAsync();
            Productos.Clear();
            foreach (var p in productos)
                Productos.Add(p);
        }

        private async Task AgregarProducto()
        {
            if (!string.IsNullOrWhiteSpace(NuevoNombre))
            {
                var producto = new Producto
                {
                    Nombre = NuevoNombre,
                    Estanteria = NuevaEstanteria,
                    Cantidad = 0
                };

                await DatabaseService.SaveProductoAsync(producto);
                Productos.Add(producto);

                NuevoNombre = string.Empty;
                NuevaEstanteria = string.Empty;
            }
        }

        private async Task EliminarProducto(Producto producto)
        {
            if (producto == null) return;

            await DatabaseService.DeleteProductoAsync(producto);
            Productos.Remove(producto);
        }

        private async Task EditarProducto(Producto producto)
        {
            if (producto == null) return;

            producto.Cantidad += 1;

            await DatabaseService.SaveProductoAsync(producto);

            int index = Productos.IndexOf(producto);
            Productos.RemoveAt(index);
            Productos.Insert(index, producto);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string nombre) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}
