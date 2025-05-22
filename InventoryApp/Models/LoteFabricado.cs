using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    public class LoteFabricado
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ProductoBaseId { get; set; }
        public string Serial { get; set; } = string.Empty;
        public DateTime FechaFabricacion { get; set; }
        public DateTime FechaDisponible { get; set; }
        public int CantidadFabricada { get; set; }
        public decimal PrecioBruto { get; set; }
        public int PorcentajeUtilidad { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
    }
}
