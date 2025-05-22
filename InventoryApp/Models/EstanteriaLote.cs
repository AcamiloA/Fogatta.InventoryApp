using SQLite;

namespace InventoryApp.Models
{
    public class EstanteriaLote
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NombreEstanteria { get; set; } = string.Empty;
        public string SerialLote { get; set; } = string.Empty;       
        public int CantidadAsignada { get; set; }  
    }
}
