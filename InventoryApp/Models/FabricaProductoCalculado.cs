namespace InventoryApp.Models
{
    public class FabricaProductoCalculado
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioBruto { get; set; }
        public int PorcentajeUtilidad { get; set; }
        public decimal PrecioVenta => PrecioBruto + (PrecioBruto * PorcentajeUtilidad / 100);
    }
}
