using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public class LoteFabricadoService
    {
        static SQLiteAsyncConnection _db;

        public static async Task Init()
        {
            if (_db != null) return;
            var path = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _db = new SQLiteAsyncConnection(path);
            await _db.CreateTableAsync<LoteFabricado>();
        }

        public static async Task<List<LoteFabricado>> ObtenerLotesConStockDisponibleAsync()
        {
            await Init();
            return await _db.Table<LoteFabricado>()
                .Where(l => l.CantidadFabricada > 0)
                .ToListAsync();
        }

        public static async Task<int> ActualizarLoteAsync(LoteFabricado lote)
        {
            await Init();
            return await _db.UpdateAsync(lote);
        }

        public static Task<int> GuardarLoteAsync(LoteFabricado lote) =>
            _db.InsertAsync(lote);

        public static async Task EliminarLoteAsync(LoteFabricado lote)
        {
            await Init();
            await _db.DeleteAsync(lote);
        }


        public static Task<List<LoteFabricado>> ObtenerLotesAsync() =>
            _db.Table<LoteFabricado>().ToListAsync();
    }
}
