using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public static class InsumoSeleccionadoService
    {
        static SQLiteAsyncConnection _database;

        public static async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<InsumoSeleccionado>();
        }

        public static async Task GuardarAsync(InsumoSeleccionado insumo)
        {
            await Init();
            await _database.InsertAsync(insumo);
        }

        public static async Task<List<InsumoSeleccionado>> ObtenerPorProductoAsync(int productoId)
        {
            await Init();
            return await _database.Table<InsumoSeleccionado>()
                .Where(i => i.ProductoBaseId == productoId)
                .ToListAsync();
        }
    }
}
