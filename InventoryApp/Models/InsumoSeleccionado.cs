using SQLite;

namespace InventoryApp.Models
{
    public class InsumoSeleccionado
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ProductoBaseId { get; set; } 
        public string Nombre { get; set; } = string.Empty;
        public string Unidad { get; set; } = string.Empty;
        public double CantidadUsada { get; set; }

        [Ignore]
        public string DescripcionVisual => $"{Nombre}: {CantidadUsada} {Unidad}";
    }
}
