
using InventoryApp.Models;
using InventoryApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
namespace InventoryApp.ViewModels
{
    public class ProductoBaseViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Insumo> InsumosDisponibles { get; set; } = [];
        public ObservableCollection<ProductoBase> ProductosBase { get; set; } = [];

        public string NombreProducto { get; set; }
        public string CategoriaProducto { get; set; }
        public ICommand GuardarProductoCommand { get; }

        private decimal precioBruto;
        public decimal PrecioBruto
        {
            get => precioBruto;
            set
            {
                if (precioBruto != value)
                {
                    precioBruto = value;
                    OnPropertyChanged(nameof(PrecioBruto));
                }
            }
        }

        private ProductoBase productoSeleccionado;
        public ProductoBase ProductoSeleccionado
        {
            get => productoSeleccionado;
            set
            {
                productoSeleccionado = value;
                if (value != null)
                {
                    NombreProducto = value.Nombre;
                    CategoriaProducto = value.Categoria;
                }

                OnPropertyChanged(nameof(ProductoSeleccionado));
            }
        }

        public ProductoBaseViewModel()
        {
            GuardarProductoCommand = new Command(async () => await GuardarProductoAsync());
            _ = CargarProductos();
            _ = CargarInsumosDisponibles();
        }

        public async Task CargarInsumosDisponibles()
        {
            await InsumoService.Init();
            List<Insumo> insumos = await InsumoService.GetInsumosAsync();

            InsumosDisponibles.Clear();
            foreach (Insumo insumo in insumos)
            {
                insumo.CantidadUsada = 0;
                insumo.Seleccionado = false;
                insumo.PropertyChanged += (s, e) => RecalcularPrecioBruto();
                InsumosDisponibles.Add(insumo);
            }

            RecalcularPrecioBruto();
        }

        private void RecalcularPrecioBruto()
        {
            PrecioBruto = InsumosDisponibles
                .Where(i => i.Seleccionado && i.CantidadUsada > 0)
                .Sum(i => i.CostoParcial);
        }

        private async Task GuardarProductoAsync()
        {
            if (string.IsNullOrWhiteSpace(NombreProducto))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingresa el nombre del producto", "OK");
                return;
            }

            await ProductoBaseService.Init();

            ProductoBase producto = new()
            {
                Nombre = NombreProducto,
                Categoria = CategoriaProducto,
                PrecioBruto = PrecioBruto
            };

            await ProductoBaseService.AddProductoBaseAsync(producto);

            int idProducto = producto.Id;

            List<InsumoSeleccionado> insumos = InsumosDisponibles
                .Where(i => i.Seleccionado)
                .Select(i => new InsumoSeleccionado
                {
                    ProductoBaseId = idProducto,
                    Nombre = i.Nombre,
                    Unidad = i.Unidad,
                    CantidadUsada = i.CantidadUsada
                }).ToList();

            foreach (var insumo in insumos)
                await InsumoSeleccionadoService.GuardarAsync(insumo);

            await Application.Current.MainPage.DisplayAlert("Éxito", "Producto base creado con receta", "OK");

        }

        public ICommand EditarProductoBaseCommand => new Command<ProductoBase>((producto) =>
        {
            ProductoSeleccionado = producto;
            NombreProducto = producto.Nombre;
            CategoriaProducto = producto.Categoria;

            OnPropertyChanged(nameof(ProductoSeleccionado));
            OnPropertyChanged(nameof(NombreProducto));
            OnPropertyChanged(nameof(CategoriaProducto));
        });

        public ICommand EliminarProductoBaseCommand => new Command<ProductoBase>(async (producto) =>
        {
            bool confirmar = await Application.Current.MainPage.DisplayAlert(
                "Eliminar",
                $"¿Deseas eliminar el producto base \"{producto.Nombre}\"?",
                "Sí", "No");

            if (!confirmar) return;

            await ProductoBaseService.DeleteProductoBaseAsync(producto);
            await CargarProductos();
        });

        public ICommand GuardarEdicionCommand => new Command(async () =>
        {
            if (ProductoSeleccionado == null)
                return;

            ProductoSeleccionado.Nombre = NombreProducto;
            ProductoSeleccionado.Categoria = CategoriaProducto;

            await ProductoBaseService.ActualizarProductoBaseAsync(ProductoSeleccionado);
            ProductoSeleccionado = null;
            await CargarProductos();
        });

        public async Task CargarProductos()
        {
            var productos = await ProductoBaseService.ObtenerTodosAsync();
            ProductosBase.Clear();

            foreach (var producto in productos)
                ProductosBase.Add(producto);
        }

        public ICommand EditarProductoCommand => new Command<ProductoBase>((producto) =>
        {
            ProductoSeleccionado = producto;
        });

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
