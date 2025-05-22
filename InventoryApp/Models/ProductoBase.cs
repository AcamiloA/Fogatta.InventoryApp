
using SQLite;

namespace InventoryApp.Models
{
    public class ProductoBase
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioBruto { get; set; }

        [Ignore]
        public string Referencia
        {
            get
            {
                if (string.IsNullOrEmpty(Nombre) || string.IsNullOrEmpty(Categoria))
                    return Nombre ?? string.Empty;

                string cat = Categoria.Length >= 3 ? Categoria.Substring(0, 3).ToUpper() : Categoria.ToUpper();
                return $"{Nombre}/{cat}";
            }
        }

        [Ignore]
        public List<Insumo> InsumosSeleccionados { get; set; } = [];
    }
}
