using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public static class EstanteriaService
    {
        static SQLiteAsyncConnection _db;

        public static async Task Init()
        {
            if (_db != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<EstanteriaLote>();
        }

        public static async Task<List<EstanteriaLote>> ObtenerAsignacionesPorLote(string serial)
        {
            await Init();
            return await _db.Table<EstanteriaLote>()
                            .Where(e => e.SerialLote == serial)
                            .ToListAsync();
        }

        public static async Task<int> GuardarAsignacionAsync(EstanteriaLote registro)
        {
            await Init();
            return await _db.InsertAsync(registro);
        }

        public static async Task<List<EstanteriaLote>> ObtenerTodasAsignaciones()
        {
            await Init();
            return await _db.Table<EstanteriaLote>().ToListAsync();
        }

        public static async Task<bool> TieneAsignacionesAsync(string serialLote)
        {
            await Init();
            var asignaciones = await _db.Table<EstanteriaLote>()
                                         .Where(e => e.SerialLote == serialLote)
                                         .ToListAsync();
            return asignaciones.Any();  
        }

    }
}
