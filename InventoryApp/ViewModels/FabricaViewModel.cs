using InventoryApp.Models;
using InventoryApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InventoryApp.ViewModels
{
    public class FabricaViewModel : INotifyPropertyChanged
    {
        public ICommand RegistrarFabricacionCommand { get; }


        public ObservableCollection<ProductoBase> ProductosBase { get; set; } = [];
        private ProductoBase productoSeleccionado;
        public ProductoBase ProductoSeleccionado
        {
            get => productoSeleccionado;
            set
            {
                if (productoSeleccionado != value)
                {
                    productoSeleccionado = value;
                    OnPropertyChanged(nameof(ProductoSeleccionado));
                    _ = CalcularPrecioBruto();
                }
            }
        }

        private decimal precioBruto;
        public decimal PrecioBruto
        {
            get => precioBruto;
            set { precioBruto = value; OnPropertyChanged(nameof(PrecioBruto)); OnPropertyChanged(nameof(PrecioVenta)); }
        }

        private int porcentajeUtilidad { get; set; } = 30;
        public int PorcentajeUtilidad
        {
            get => porcentajeUtilidad;
            set
            {
                if (porcentajeUtilidad != value)
                {
                    porcentajeUtilidad = value;
                    OnPropertyChanged(nameof(PorcentajeUtilidad));
                    OnPropertyChanged(nameof(PrecioVenta));
                }
            }
        }

        private int cantidadFabricada;
        public int CantidadFabricada
        {
            get => cantidadFabricada;
            set
            {
                if (cantidadFabricada != value)
                {
                    cantidadFabricada = value;
                    OnPropertyChanged(nameof(CantidadFabricada));
                    GenerarSerial();
                }
            }
        }

        private string serialLote;
        public string SerialLote
        {
            get => serialLote;
            set
            {
                if (serialLote != value)
                {
                    serialLote = value;
                    OnPropertyChanged(nameof(SerialLote));
                }
            }
        }


        public decimal PrecioVenta => PrecioBruto + (PrecioBruto * PorcentajeUtilidad / 100);

        private DateTime fechaFabricacion = DateTime.Today;
        public DateTime FechaFabricacion
        {
            get => fechaFabricacion;
            set
            {
                if (fechaFabricacion != value)
                {
                    fechaFabricacion = value;
                    OnPropertyChanged(nameof(FechaFabricacion));
                    OnPropertyChanged(nameof(FechaDisponible));
                }
            }
        }

        public DateTime FechaDisponible => FechaFabricacion.AddDays(15);

        public FabricaViewModel()
        {
            RegistrarFabricacionCommand = new Command(async () => await RegistrarLoteAsync());
            _ = CargarProductos();
        }

        public async Task CargarProductos()
        {
            await ProductoBaseService.Init();
            List<ProductoBase> productos = await ProductoBaseService.GetProductosBaseAsync();
            ProductosBase.Clear();
            foreach (var p in productos)
                ProductosBase.Add(p);
        }

        public async Task CalcularPrecioBruto()
        {
            if (ProductoSeleccionado == null) return;

            await ProductoBaseService.Init();
            await InsumoService.Init();

            List<RecetaDetalle> receta = await ProductoBaseService._database.Table<RecetaDetalle>()
                .Where(r => r.ProductoBaseId == ProductoSeleccionado.Id).ToListAsync();

            List<Insumo> insumos = await InsumoService.GetInsumosAsync();

            decimal total = 0;
            foreach (var r in receta)
            {
                Insumo insumo = insumos.FirstOrDefault(i => i.Id == r.InsumoId);
                if (insumo != null && insumo.CantidadTotal > 0)
                {
                    total += insumo.PrecioTotal / (decimal)insumo.CantidadTotal * (decimal)r.CantidadUsada;
                }
            }

            PrecioBruto = total;
        }

        public void GenerarSerial()
        {
            if (ProductoSeleccionado != null && CantidadFabricada > 0)
            {
                string nombre = ProductoSeleccionado.Nombre.Replace(" ", "").Replace("-", "").Replace(":", "");
                string categoria = ProductoSeleccionado.Categoria?.Replace(" ", "").ToUpper() ?? "XXX";
                string prefijoCat = categoria.Length >= 3 ? categoria.Substring(0, 3) : categoria.PadRight(3, 'X');
                string fecha = DateTime.Now.ToString("yyyyMMdd");

                SerialLote = $"{nombre}-{prefijoCat}-{fecha}";
            }
        }

        public async Task RegistrarLoteAsync()
        {
            if (ProductoSeleccionado == null || CantidadFabricada <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Completa todos los datos.", "OK");
                return;
            }

            await LoteFabricadoService.Init();

            LoteFabricado lote = new() 
            {
                ProductoBaseId = ProductoSeleccionado.Id,
                Serial = SerialLote,
                FechaFabricacion = FechaFabricacion,
                FechaDisponible = FechaDisponible,
                CantidadFabricada = CantidadFabricada,
                PrecioBruto = PrecioBruto,
                PorcentajeUtilidad = PorcentajeUtilidad,
                PrecioVenta = PrecioVenta,
                Stock = CantidadFabricada 
            };

            await LoteFabricadoService.GuardarLoteAsync(lote);

            await Application.Current.MainPage.DisplayAlert("Registrado", $"Lote {SerialLote} registrado.", "OK");
        }

        

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
