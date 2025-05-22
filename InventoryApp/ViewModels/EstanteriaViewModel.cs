using InventoryApp.Models;
using InventoryApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace InventoryApp.ViewModels
{
    public class EstanteriaViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<LoteFabricado> LotesDisponibles { get; set; } = new();
        public ObservableCollection<EstanteriaLote> Asignaciones { get; set; } = new();

        private LoteFabricado loteSeleccionado;

        public LoteFabricado LoteSeleccionado
        {
            get => loteSeleccionado;
            set
            {
                if (loteSeleccionado != value)
                {
                    loteSeleccionado = value;

                    OnPropertyChanged(nameof(LoteSeleccionado));
                    OnPropertyChanged(nameof(StockDisponible));
                }
            }
        }

        private bool mostrarFormularioAsignacion = false;
        public bool MostrarFormularioAsignacion
        {
            get => mostrarFormularioAsignacion;
            set
            {
                mostrarFormularioAsignacion = value;
                OnPropertyChanged(nameof(MostrarFormularioAsignacion));
            }
        }

        public string NombreEstanteria { get; set; }
        public int CantidadAsignada { get; set; }
        public int StockDisponible
        {
            get
            {
                if (LoteSeleccionado == null) return 0;

                var asignados = Asignaciones
                    .Where(a => a.SerialLote == LoteSeleccionado.Serial)
                    .Sum(a => a.CantidadAsignada);

                return LoteSeleccionado.Stock - asignados;
            }
        }

        public EstanteriaViewModel()
        {
            _ = CargarLotesDisponibles();
            _ = CargarAsignaciones();
        }

        public ICommand AsignarCommand => new Command(async () =>
        {
            if (LoteSeleccionado == null || string.IsNullOrWhiteSpace(NombreEstanteria) || CantidadAsignada <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Completa todos los datos", "OK");
                return;
            }

            // Obtener asignaciones existentes del lote
            var asignaciones = await EstanteriaService.ObtenerAsignacionesPorLote(LoteSeleccionado.Serial);
            int totalAsignado = asignaciones.Sum(a => a.CantidadAsignada);

            // Validar que la nueva cantidad no exceda el stock disponible
            if (totalAsignado + CantidadAsignada > LoteSeleccionado.Stock)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Stock insuficiente",
                    "La cantidad supera el stock disponible para este lote.",
                    "OK");
                return;
            }

            // Guardar nueva asignación
            var asignacion = new EstanteriaLote
            {
                SerialLote = LoteSeleccionado.Serial,
                NombreEstanteria = NombreEstanteria,
                CantidadAsignada = CantidadAsignada
            };

            await EstanteriaService.GuardarAsignacionAsync(asignacion);

            await Application.Current.MainPage.DisplayAlert("Asignado", "Lote asignado a estantería.", "OK");

            MostrarFormularioAsignacion = false;
            await CargarLotesDisponibles();

            // Opcional: limpiar campos
            NombreEstanteria = string.Empty;
            CantidadAsignada = 0;
            OnPropertyChanged(nameof(NombreEstanteria));
            OnPropertyChanged(nameof(CantidadAsignada));

            await CargarAsignaciones();
            OnPropertyChanged(nameof(StockDisponible));
        });

        public ICommand EliminarLoteCommand => new Command<LoteFabricado>(async (lote) =>
        {
            bool tieneAsignaciones = await EstanteriaService.TieneAsignacionesAsync(lote.Serial);
            if (tieneAsignaciones)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "No puedes eliminar este lote porque ya fue asignado a una estantería.", "OK");
                return;
            }

            bool confirmacion = await Application.Current.MainPage.DisplayAlert(
                "Confirmar", $"¿Eliminar el lote {lote.Serial}?", "Sí", "No");

            if (confirmacion)
            {
                await LoteFabricadoService.EliminarLoteAsync(lote);
                await CargarLotesDisponibles(); 
                await CargarAsignaciones();  
            }
        });


        public async Task CargarLotesDisponibles()
        {
            List<LoteFabricado> lotes = await LoteFabricadoService.ObtenerLotesConStockDisponibleAsync();
            LotesDisponibles.Clear();
            foreach (var lote in lotes)
                LotesDisponibles.Add(lote);
        }

        public async Task CargarAsignaciones()
        {
            var registros = await EstanteriaService.ObtenerTodasAsignaciones();
            Asignaciones.Clear();

            foreach (var a in registros)
                Asignaciones.Add(a);

        }


        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
