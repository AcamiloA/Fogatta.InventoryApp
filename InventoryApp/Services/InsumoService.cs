using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public class InsumoService
    {
        static SQLiteAsyncConnection _database;

        public static async Task Init()
        {
            if (_database != null) return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _database = new SQLiteAsyncConnection(path);
            await _database.CreateTableAsync<Insumo>();
        }

        public static Task<List<Insumo>> GetInsumosAsync() =>
            _database.Table<Insumo>().ToListAsync();

        public static Task<int> AddInsumoAsync(Insumo insumo) =>
            _database.InsertAsync(insumo);

        public static Task<int> DeleteInsumoAsync(Insumo insumo) =>
            _database.DeleteAsync(insumo);
    }
}
