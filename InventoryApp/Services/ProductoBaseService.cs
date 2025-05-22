using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public class ProductoBaseService
    {
        public static SQLiteAsyncConnection _database;

        public static async Task Init()
        {
            if (_database != null) return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _database = new SQLiteAsyncConnection(path);

            await _database.CreateTableAsync<ProductoBase>();
            await _database.CreateTableAsync<RecetaDetalle>();
        }

        public static Task<List<ProductoBase>> GetProductosBaseAsync() =>
            _database.Table<ProductoBase>().ToListAsync();

        public static Task<int> AddProductoBaseAsync(ProductoBase producto) =>
            _database.InsertAsync(producto);

        public static Task<int> DeleteProductoBaseAsync(ProductoBase producto) =>
            _database.DeleteAsync(producto);

        public static async Task ActualizarProductoBaseAsync(ProductoBase producto)
        {
            await Init();
            await _database.UpdateAsync(producto);
        }

        public static async Task<List<ProductoBase>> ObtenerTodosAsync()
        {
            await Init();
            return await _database.Table<ProductoBase>().ToListAsync();
        }

        public static async Task<List<ProductoBase>> ObtenerTodosConRecetaAsync()
        {
            await Init();
            var productos = await _database.Table<ProductoBase>().ToListAsync();

            foreach (var producto in productos)
            {
                var insumosSeleccionados = await _database.Table<InsumoSeleccionado>()
                                                        .Where(x => x.ProductoBaseId == producto.Id)
                                                        .ToListAsync();

                List<Insumo> insumos = [.. insumosSeleccionados.Select(i => new Insumo
                {
                    Nombre = i.Nombre,
                    Unidad = i.Unidad,
                    CantidadTotal = i.CantidadUsada
                })];

                producto.InsumosSeleccionados = insumos;
            }

            return productos;
        }
    }
}
