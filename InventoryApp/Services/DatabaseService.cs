using InventoryApp.Models;
using SQLite;

namespace InventoryApp.Services
{
    public class DatabaseService
    {

        private static SQLiteAsyncConnection _database;

        public static async Task Init()
        {
            if (_database != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "inventario.db");
            _database = new SQLiteAsyncConnection(databasePath);

            await _database.CreateTableAsync<Producto>();
        }

        public static Task<List<Producto>> GetProductosAsync() =>
                                            _database.Table<Producto>().ToListAsync();

        public static Task<int> SaveProductoAsync(Producto producto)
        {
            if (producto.Id != 0)
                return _database.UpdateAsync(producto);
            else
                return _database.InsertAsync(producto);
        }

        public static Task<int> DeleteProductoAsync(Producto producto) =>
                                            _database.DeleteAsync(producto);
    }
}
