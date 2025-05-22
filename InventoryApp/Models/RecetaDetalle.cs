using SQLite;

namespace InventoryApp.Models
{
    public class RecetaDetalle
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ProductoBaseId { get; set; }
        public int InsumoId { get; set; }
        public double CantidadUsada { get; set; }
    }
}
